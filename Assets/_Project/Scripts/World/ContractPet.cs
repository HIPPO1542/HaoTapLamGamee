using System;
using System.Collections;
using MaPhap.Core;
using MaPhap.Stats;
using MaPhap.Combat;
using MaPhap.Player;
using MaPhap.Elements;
using MaPhap.Enemies;
using UnityEngine;

namespace MaPhap.World
{
    public sealed class ContractPet : MonoBehaviour
    {
        private SpriteRenderer _visual;
        private Sprite[] _frames;
        private readonly Placeholder.CompanionArt _art = new();
        private readonly CompanionMotion _motion = new CompanionMotion();
        private PlayerMotor2D _motor;
        private OriginJourney _owner;
        private PlayerFocus _focus;
        private Damageable _body, _enemy, _last;
        private Companion _pet;
        private HuntProgress H => _owner.Profile.Pass;
        private static CompanionRules R => CompanionRules.Data;
        private CharacterStats Master => _owner.Stats;
        private CharacterStats Body => _body.Stats;
        private readonly System.Random _rng=new System.Random();
        private float _think,_guard,_shieldEnd,_rage,_first,_recent,_hitUntil,_nextGuard;
        private long _nextKi,_nextRegen,_absorbed,_support,_carry;
        private bool _manual, _petHit;
        public bool Fused {get;private set;}
        private Damageable _opponent;
        private bool _arena;
        private bool Duel => _opponent && _opponent.isActiveAndEnabled;
        private int Trait => Duel ? R.pkTrait : 100;

        // Chỉ bên điều phối trận đấu cấp đối thủ. Pet không tự mở PK.
        public void SetDuel(Damageable opponent,bool arena=false)
        {
            if (!_owner || opponent && (opponent.transform==transform || !opponent.TryGetComponent<OriginJourney>(out _))) return;
            if(Fused && _opponent!=opponent) Split();
            _opponent=opponent;
            _arena=arena && opponent;
            _enemy=null;
            _guard=0;
            StopAllCoroutines();
        }
        public bool Active => _body && _body.isActiveAndEnabled && !_body.Stats.IsDead;
        private int Kind => _pet.Species;
        private long Now => BossHunt.Now;

        public void Bind(int contract,int species=0)
        {
            if(!TryGetComponent(out _owner))
            {
                Display(species,0);
                return;
            }
            if(Fused && (contract==0 || H.Pet!=_pet)) Split();
            if(_pet!=null && _pet!=H.Pet)
            {
                StopAllCoroutines();
                _guard=_rage=0;
                _support=_carry=0;
                _manual=false;
                _enemy=null;
                if (_body) Body.SetShield(0);
            }
            _pet=H.Pet;
            _focus=GetComponent<PlayerFocus>();
            if(contract==0 || !_pet.Owned)
            {
                StopAllCoroutines();
                if(_absorbed>0 && Master.Shield==_absorbed) Master.SetShield(0);
                _absorbed=0;
                if(_visual) _visual.gameObject.SetActive(false);
                enabled=false;
                return;
            }
            enabled=true;
            Display(Kind,_pet.Stage);
            if(!_body)
            {
                var go=_visual.gameObject;
                go.SetActive(false);
                var stats=go.AddComponent<CharacterStatsComponent>();
                _body=go.AddComponent<Damageable>();
                _body.Friendly=true;
                _body.Setup(stats,_visual);
                go.AddComponent<StatusEffects>();
                Body.HpChanged+=Changed;
                Body.KiChanged+=KiChanged;
                Body.Died+=Killed;
                GetComponent<Damageable>().Blocked+=ShieldUsed;
                Master.Died+=Split;
            }
            Refresh();
            if(!Fused && H.FusionEnd>Now && _pet.ReviveAt==0) Merge();
        }

        public int VisualStage { get; private set; }
#if UNITY_EDITOR
        private int _previewStage = -1;

        internal void PreviewStage(int stage)
        {
            if (!_owner || !_owner.Profile.IsTrial || _pet == null) return;
            _previewStage = Mathf.Clamp(stage, -1, 3);
            Display(Kind, _pet.Stage);
        }
#endif

        private void Display(int species,int stage)
        {
            if(!_visual)
            {
                _visual=new GameObject("Pet_KheUoc").AddComponent<SpriteRenderer>();
                _visual.transform.SetParent(transform,false);
                _visual.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = 3;
                _visual.sortingOrder=13;
                _visual.transform.position=transform.position+Vector3.left;
            }
            _motor = GetComponent<PlayerMotor2D>();
#if UNITY_EDITOR
            if (_previewStage >= 0) stage = _previewStage;
#endif
            VisualStage = stage;
            _motion.Reset(species, stage);
            _frames=Placeholder.BeastArt.Frames(species,stage);
            _visual.sprite=_frames[0];
            _art.Bind(_visual, species, stage);
        }

        public void Refresh()
        {
            if(!enabled || !_body || Fused) return;
            if(_pet.ReviveAt==0)
            {
                _pet.Learn(_rng);
                Body.RestoreProgress(_pet.Settings,0,0,_pet.Hp,_pet.Ki);
                Body.DamageTakenPercent=_pet.Passive==2 ? -10*_pet.Strength(2)/100:0;
            }
            _body.gameObject.SetActive(_pet.ReviveAt==0 && !Master.IsDead);
        }

        private void Changed(long hp,long max) => _pet.Hp=hp;
        private void KiChanged(long ki,long max) => _pet.Ki=ki;
        private void Killed()
        {
            _pet.ReviveAt=Now+R.revive;
            _body.gameObject.SetActive(false);
            _owner.Save();
        }

        public string ToggleFusion()
        {
            if(Fused) { Split(); return "Đã tách"; }
            if(H.Training==3 && OriginJourney.Now>=_owner.Profile.CombatUntil) return "Hãy thử trong trận chiến";
            if(H.Training<3 || H.Training==3 && H.Kills<50) return "Cần cùng Pet hạ 50 quái trong KT-03";
            if(!Active || Master.IsDead || H.FusionNext>Now) return "Chưa thể Nhập Thể";
            if(!Body.TrySpendKi((Body.MaxKi*R.fusionCost+99)/100)) return "Pet thiếu KI";
            H.FusionEnd=Now+R.duration;
            H.FusionNext=Now+R.cooldown;
            H.Training=4;
            Merge();
            _owner.Save();
            return "Đã Nhập Thể";
        }

        private void Merge()
        {
            Fused=true;
            _enemy=null;
            _body.gameObject.SetActive(false);
            long Share(int i,long value) => Math.Min((long)_pet.Raw(i)*R.transfer[_pet.Link]*(Duel?R.pkShare:100)/10000,
                i==4?R.limit[i]:value*R.limit[i]/100);
            Master.SetCompanion(Share(0,Master.MaxHp),Share(1,Master.MaxKi),Share(2,Master.CongLuc),
                Share(3,Master.Giap),Share(4,Master.ChiMang));
            _nextRegen=Now+5;
            _last=null;
            if(!_crest)
            {
                _crest=new GameObject("Ấn Linh Thú").AddComponent<SpriteRenderer>();
                _crest.transform.SetParent(transform,false);
                _crest.sortingOrder=15;
            }
            _crest.transform.localPosition=Vector3.up*.87f;
            _crest.sprite=_frames[0];
            _crest.transform.localScale=Vector3.one*.5f;
            _crest.enabled=true;
        }
        private SpriteRenderer _crest;
        private void Split()
        {
            if(!Fused) return;
            Fused=false;
            H.FusionEnd=0;
            Master.SetCompanion();
            _crest.enabled=false;
            Refresh();
        }

        private void ShieldUsed(long amount)
        {
            long used=Math.Min(amount,_absorbed);
            _absorbed-=used;
            if(Kind==2) _support+=used;
        }

        public long Outgoing(Damageable target,long raw,bool crit)
        {
            if(!Fused) return raw;
            if(Kind==1 && crit) return raw+(long)(raw*(5+10*_pet.Link/9f)*Trait/20000);
            if(Kind != 0) return raw;
            if(_last!=target || Time.time-_recent>3) { _last=target; _first=Time.time; }
            _recent=Time.time;
            if(Time.time-_first<5) return raw;
            float pct=3+5*_pet.Link/9f;
            if(!target.TryGetComponent<StatusEffects>(out var state) || !state.IsBoss) pct=Math.Min(4,pct);
            return raw+(long)(raw*pct*Trait/10000);
        }

        public long Incoming(long damage)
        {
            if(Fused && Kind==2) return damage-(long)(damage*(3+5*_pet.Link/9f)*Trait/10000);
            if(!Active) return damage;
            if (_pet.Passive==7 && Master.Hp*10<Master.MaxHp*3 && Time.time>=_nextGuard)
            {
                _nextGuard=Time.time+30;
                _guard=Time.time+4;
                _reduction=8*_pet.Strength(2)/100;
            }
            return _guard>Time.time ? damage*(100-_reduction)/100 : damage;
        }
        private int _reduction;

        public void Gain(long dealt,bool killed)
        {
            if(Duel || !enabled || !Fused && !Active || Master.IsDead) return;
            int stage=_pet.Stage;
            long support=Math.Min(_support,dealt);
            _support-=support;
            long units=Fused?20*dealt:_petHit?100*dealt:30*dealt+70*support;
            _carry+=units*(Now<_pet.FoodUntil?3:2);
            _pet.TL+=_carry/200;
            _pet.TN+=_carry/200;
            _carry%=200;
            if(killed && !Fused)
            {
                if(H.Training==3 && H.Kills<50) H.Kills++;
                _pet.Train(2);
            }
            if(stage==_pet.Stage) return;
            _pet.Learn(_rng);
            Display(Kind,_pet.Stage);
            Refresh();
            CombatText.Show(transform.position+Vector3.up,_pet.Name+" • "+_pet.Move(_pet.Stage),CombatText.Notice);
        }

        public bool Eat(int index)
        {
            if(_arena || H.Food[index]<=0 || !Active) return false;
            if(index==3) _pet.FoodUntil=Math.Max(Now,_pet.FoodUntil)+1800;
            else
            {
                if(_pet.NextMeal>Now || Body.Hp==Body.MaxHp && Body.Ki==Body.MaxKi) return false;
                Heal(Body,Body.MaxHp*R.food[index]/100);
                Body.RestoreKi(Body.MaxKi*R.food[index]/100);
                _pet.NextMeal=Now+15;
            }
            H.Food[index]--;
            return true;
        }

        public void Order() => _manual=true;
        private void Heal(CharacterStats to,long amount)
        {
            if(_pet.Element==ElementType.Moc) amount=amount*112/100;
            if(to==Body && _pet.Passive==8) amount+=amount*15*_pet.Strength(2)/10000;
            if(to==Master && Duel) amount=amount*R.pkHeal/100;
            long before=to.Hp;
            to.Heal(amount);
            if(to==Master && Kind==3) _support+=to.Hp-before;
        }

        private void Protect(long amount,float duration)
        {
            if(Duel) amount=amount*R.pkShield/100;
            if(amount<=Master.Shield) return;
            Master.SetShield(amount);
            _absorbed=amount;
            _shieldEnd=Time.time+duration;
        }

        private bool Valid(Damageable d)
        {
            if (!d || !d.isActiveAndEnabled || d.Stats.IsDead) return false;
            if(Duel) return d==_opponent && Vector2.Distance(d.transform.position,transform.position)<=R.leash;
            if (d.Friendly ||
                !d.TryGetComponent<EnemyController>(out var foe) || foe.Protected(GetComponent<Damageable>())) return false;
            if(foe.Youth && (_focus.Chosen!=d || !foe.CanHitYoung)) return false;
            return Vector2.Distance(d.transform.position,transform.position)<=R.leash;
        }

        private Damageable Choose()
        {
            if (_pet.Mode==0) return null;
            if(Duel) return Valid(_opponent)?_opponent:null;
            if (_pet.Mode==2 && Valid(_focus.Chosen)) return _focus.Chosen;
            float r=R.aggro;
            Damageable best=null;
            foreach(var f in FocusTarget.Active)
            {
                if(!f || !f.Alive) continue;
                var d=f.Damageable;
                float dist=Vector2.Distance(f.transform.position,transform.position);
                if(dist>r || !Valid(d)) continue;
                if(_pet.Mode==1)
                {
                    var t=d.GetComponent<EnemyController>().Target;
                    if(!t || t!=_body && t.transform!=transform) continue;
                }
                best=d;
                r=dist;
            }
            return best;
        }

        private void Update()
        {
            if (!_owner || MapTravel.Busy) return;
            if(_absorbed>0 && Time.time>=_shieldEnd)
            {
                if(Master.Shield==_absorbed) Master.SetShield(0);
                _absorbed=0;
            }
            if(Fused)
            {
                if(Now>=H.FusionEnd || Master.IsDead) Split();
                else if(Kind==3 && Now>=_nextRegen)
                {
                    _nextRegen=Now+5;
                    double pct=(.5+_pet.Link/9d)*Trait/10000;
                    Master.Heal((long)(Master.MaxHp*pct));
                    Master.RestoreKi((long)(Master.MaxKi*pct));
                }
                return;
            }
            if (Master.IsDead) { _body.gameObject.SetActive(false); return; }
            if(_pet.ReviveAt>Now || _arena && _pet.ReviveAt>0) return;
            if(_pet.ReviveAt>0)
            {
                _pet.ReviveAt=0;
                _pet.Hp=_pet.Total(0)*3/10;
                _pet.Ki=_pet.Total(1)*3/10;
                Refresh();
            }
            if(!_body.gameObject.activeSelf) Refresh();
            if(Time.time<_think) return;
            _think=Time.time+.2f;
            if(_pet.Allocate()) Refresh();
            if(!Duel && _pet.Diet>0 && (Body.Hp*100<=Body.MaxHp*_pet.Diet || Body.Ki*100<=Body.MaxKi*_pet.Diet))
                for(int i=0;i<3;i++) if(Eat(i)) break;
            for(int i=GoldPickup.Active.Count-1;i>=0;i--)
            {
                var gold=GoldPickup.Active[i];
                if(gold && gold.Rights.OwnedBy(Master) && Vector2.Distance(gold.transform.position,_body.transform.position)<=5)
                    _owner.GetComponent<PlayerWallet>().Add(gold.TryPick(Master));
            }
            _enemy=Choose();
            if (!_enemy || !_body.GetComponent<StatusEffects>().CanAct) return;
            if(_pet.Passive==6 && Now>=_nextKi) { Body.RestoreKi(Body.MaxKi*2*_pet.Strength(2)/10000); _nextKi=Now+6; }
            if(Vector2.Distance(_body.transform.position,_enemy.transform.position)>(Kind==1 || Kind==2?1.7f:6f)) return;
            if (_pet.Stage==3 && (_manual || _pet.AutoSpecial) && Special()) { _manual=false; return; }
            if(_pet.Stage>=1 && Skill()) return;
            if(Now<_pet.Next[0]) return;
            _pet.Next[0]=Now+R.normalCd;
            if(Hit(_enemy,Mathf.Lerp(R.first[Kind],R.last[Kind],(_pet.Level(0)-1)/6f))) _pet.Train(0);
        }

        private bool Pay(int slot,int fee,int seconds)
        {
            if(Now<_pet.Next[slot]) return false;
            long value=(Body.MaxKi*fee*(_pet.Element==ElementType.Thuy?90:100)+9999)/10000;
            if(!Body.TrySpendKi(value)) return false;
            _pet.Next[slot]=Now+seconds;
            return true;
        }

        private bool Hit(Damageable target,float pct,int pierce=0,bool skill=false,int crit=0)
        {
            if(!Valid(target) || !Active) return false;
            if(skill && _pet.Element==ElementType.Hoa) pct*=1.1f;
            var roll=DamageCalculator.Roll(Body.CongLuc,pct*(Time.time<_rage?_rageFactor:1),Body.CritChance+crit,_rng);
            int counter=0;
            if(target.TryGetComponent<ElementAffinity>(out var affinity) &&
               TryGetComponent<PlayerElement>(out var player) && player.Current)
                counter=ElementCounter.DamagePercent(_pet.Element,affinity.Type,player.Current.CounterStrength(target.GetComponent<StatusEffects>().IsBoss,false));
            _hitUntil=Time.time+.2f;
            _petHit=true;
            long dealt;
            try { dealt=target.ReceiveHit(Duel?roll.Amount*R.pkDamage/100:roll.Amount,roll.Critical,pierce,Master,counter); }
            finally { _petHit=false; }
            if(_pet.Passive==5) Heal(Body,dealt*5*_pet.Strength(2)/10000);
            return dealt>0;
        }
        private float _rageFactor;
        private IEnumerator Combo(Damageable d,int n,float pct,int pierce,float delay)
        {
            for(int i=0;i<n && Active && Valid(d) && _pet.Mode!=0;i++)
            {
                Hit(d,pct,pierce,true);
                yield return new WaitForSeconds(delay);
            }
        }

        private bool Skill()
        {
            int id=_pet.Skill;
            if(id==5 && Master.Hp==Master.MaxHp && Body.Hp==Body.MaxHp) return false;
            int cooldown=R.cd[id];
            if(_pet.Passive==9) cooldown=Mathf.RoundToInt(cooldown*(1-.0008f*_pet.Strength(2)));
            if(!Pay(1,R.skillCost,cooldown)) return false;
            float pct=R.skills[id]*_pet.Strength(1)/100f;
            switch(id)
            {
                case 0: StartCoroutine(Combo(_enemy,3,pct,0,.13f)); break;
                case 1: Hit(_enemy,pct,20,true); break;
                case 2:
                    int remaining=2;
                    Vector3 p=_enemy.transform.position;
                    _near.Clear();
                    foreach(var f in FocusTarget.Active)
                    {
                        if(f && f.Damageable!=_enemy && Valid(f.Damageable) &&
                            (f.transform.position-p).sqrMagnitude<=9) { _near.Add(f.Damageable); if(--remaining==0) break; }
                    }
                    Hit(_enemy,pct,0,true);
                    foreach(var d in _near) Hit(d,pct,0,true);
                    break;
                case 3: _rage=Time.time+5; _rageFactor=1+pct/100; break;
                case 4: Protect((long)(Body.MaxHp*pct/100),4); break;
                case 5: Heal(Master.Hp*Body.MaxHp<Body.Hp*Master.MaxHp?Master:Body,(long)(Body.MaxHp*pct/100));break;
                case 6: if(Hit(_enemy,pct,0,true)) Body.RestoreKi(Body.MaxKi/20);break;
                case 7:
                    if(Hit(_enemy,pct,0,true) && _enemy.TryGetComponent<StatusEffects>(out var status) && !status.IsBoss) status.ApplyRoot(1.2f*(Duel?R.pkControl:100)/100);
                    break;
            }
            _pet.Train(1);
            return true;
        }

        private readonly System.Collections.Generic.List<Damageable> _near=new(2);
        private bool Special()
        {
            var foe=_enemy.GetComponent<EnemyController>();
            if(!_manual && ((Kind==2 && Master.Hp*10>=Master.MaxHp*4 && (!foe || !foe.WindingUp)) ||
                (Kind==3 && Master.Hp*100>=Master.MaxHp*45))) return false;
            if(Kind==3 && Master.Hp==Master.MaxHp && Master.Ki==Master.MaxKi && Body.Hp==Body.MaxHp) return false;
            if(!Pay(3,R.cost[Kind],R.specialCd[Kind])) return false;
            float scale=_pet.Strength(3)/100f;
            switch(Kind)
            {
                case 0: StartCoroutine(Combo(_enemy,5,R.burst[0]*scale,15,.4f));break;
                case 1: Hit(_enemy,R.burst[_enemy.Stats.Hp*4<_enemy.Stats.MaxHp?2:1]*scale,0,true,10);break;
                case 2:
                    Protect((long)Math.Min(Body.MaxHp*.2*scale,Master.MaxHp*.12),5);
                    _guard=Time.time+5; _reduction=12;
                    break;
                case 3:
                    Heal(Master,(long)Math.Min(Body.MaxHp*.15*scale,Master.MaxHp*.1));
                    Heal(Body,(long)(Body.MaxHp*.2*scale));
                    Master.RestoreKi((long)(Master.MaxKi*.03*scale));
                    if(TryGetComponent<StatusEffects>(out var state)) state.CleanseOne();
                    break;
            }
            CombatText.Show(_visual.transform.position,_pet.Move(3),CombatText.Notice);
            _pet.Train(3);
            return true;
        }

        private void OnDestroy()
        {
            _motion.Dispose();
            _art.Dispose();
        }

        private void LateUpdate()
        {
            if(!_visual || !_visual.gameObject.activeInHierarchy) return;
            if(_owner && _pet==null) return;
            bool fighting = _enemy && !_enemy.Stats.IsDead;
            Vector3 target = fighting ? _enemy.transform.position : transform.position;
            _motion.Step(_visual, _frames, transform.position, target, fighting,
                _hitUntil > Time.time, !_motor || _motor.FacingRight);
            _art.Step(_visual, Mathf.Max(0, Array.IndexOf(_frames, _visual.sprite)), _hitUntil > Time.time);
        }
    }
}
