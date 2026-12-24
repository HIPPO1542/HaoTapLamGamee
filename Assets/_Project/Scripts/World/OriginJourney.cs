using System;
using MaPhap.Combat;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Player;
using MaPhap.Placeholder;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MaPhap.World
{
    /// <summary>Chỉ gắn cho nhân vật đi từ màn khởi đầu. Các scene thử vẫn độc lập.</summary>
    public sealed partial class OriginJourney : MonoBehaviour
    {
        public OriginProfile Profile { get; private set; }
        public OriginSettings Data { get; private set; }
        public VillageLore Lore { get; private set; }
        public string Here { get; private set; }
        public string LocationId { get; private set; }
        public bool Town => Here == OriginRoute.Town;
        public bool Station => Here == "Map_Lang" && Profile.AtStation;
        public bool Village => Here == "Map_Lang" && !Profile.AtStation;
        public long Gold => _wallet.Gold;
        private OriginCounter _counter;
        private int? _trip;
        private long _nextRegen, _lastPotionTick;
        public bool Home => Here == "Map_Nha";
        public static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        public CharacterStats Stats { get; private set; }
        private PlayerWallet _wallet;
        private HudController _hud;
        private OriginTracker _view;
        private OriginVillage _village;
        public VillageLayout Layout => _village.Layout;
        private PlayerFocus _focus;
        private MeleeStrikeSkill _strike;
        private OriginEffect _impact, _collect;
        private string _firstPrey, _secondPrey;
        private float _nextSave;
        private bool _persistent, _leaving;
        public bool Available => !MapTravel.Busy && !_leaving && !Stats.IsDead && !_hud.MenuOpen;

        public void Begin(OriginProfile profile, OriginSettings data, bool persistent = true)
        {
            Profile = profile;
            profile.Zone=Mathf.Clamp(profile.Zone,1,HiddenMaps.Zones);
            if (profile.Mq06TurnedIn) profile.Quests.Stage = Chapter.Finished;
            _homeLore = VillageLore.For(profile.Element);
            _targets = data.Targets(profile.Element);
            Data = data;
            Lore = VillageLore.For(profile.Element);
            _persistent = persistent;
            Stats = GetComponent<CharacterStatsComponent>().Stats;
            profile.Inventory.Apply(profile.Element, Stats, data);
            if (TryGetComponent<PlayerAnimator>(out _))
            {
                if (!TryGetComponent<CharacterEquipment>(out var outfit)) outfit = gameObject.AddComponent<CharacterEquipment>();
                outfit.SyncInventory(profile);
#if UNITY_EDITOR
                if (profile.IsTrial && !TryGetComponent<CharacterDemo>(out _)) gameObject.AddComponent<CharacterDemo>();
#endif
            }
            _nextRegen = Now + data.RegenSeconds;
            _lastPotionTick = Now;
            GetComponent<Damageable>().HitBy += RecordCombat;
            var element = GetComponent<PlayerElement>();
            element.Set(profile.Element);
            element.enabled = false;
            GetComponent<PlayerDomain>().enabled = false;
            GetComponent<PlayerVariant>().enabled = false;
            Stats.RestoreProgress(profile.Base, profile.Tl, profile.Tn, profile.Hp, profile.Ki);
            _wallet = GetComponent<PlayerWallet>();
            _wallet.Add(profile.Gold);
            _focus = GetComponent<PlayerFocus>();
            _strike = GetComponent<MeleeStrikeSkill>();
            _strike.DirectHit += Strike;
            _hud = FindAnyObjectByType<HudController>();
            _hud.SetCharacterName(profile.Name);
            _view = gameObject.AddComponent<OriginTracker>();
            _view.Bind(this, _hud);
            _counter = gameObject.AddComponent<OriginCounter>();
            _counter.Bind(this, _hud);
            _impact = OriginEffect.Create(transform, data.Impact, 0.52f);
            _collect = OriginEffect.Create(transform, data.Collect, 0.65f);
            WorldLabel.Create(transform, profile.Name, Vector3.up * 1.15f, Color.white, 27);
            SyncSlots();
            EnterMap(profile.Map, true);
            SyncPet();
            gameObject.AddComponent<CompanionPanel>().Bind(this,_hud);
#if UNITY_EDITOR
            if (profile.IsTrial) gameObject.AddComponent<TrialPanel>().Bind(this, _hud);
#endif
        }

        private void SyncSlots()
        {
            var slots = GetComponent<SkillUnlocks>();
            for (int n = 1; n <= SkillUnlocks.SlotCount; n++) slots.Set(n, n <= Profile.OpenSlots);
        }

        public void SyncPet()
        {
            int id = Profile.Inventory.ActiveContract;
            var beast=Profile.Pass.Pet;
            if(beast.Owned && id==0 && beast.RestAt==0) beast.RestAt=BossHunt.Now;
            if(id!=0 && beast.RestAt>0)
            {
                long now=BossHunt.Now;
                long ticks=Math.Clamp(now-Math.Max(beast.RestAt,beast.ReviveAt),0,100);
                beast.RestAt=0;
                if(beast.ReviveAt>0 && beast.ReviveAt<=now)
                {
                    beast.Hp=beast.Total(0)*3/10;
                    beast.Ki=beast.Total(1)*3/10;
                    beast.ReviveAt=0;
                }
                beast.Hp=Math.Min(beast.Total(0),beast.Hp+ticks*beast.Total(0)/100);
                beast.Ki=Math.Min(beast.Total(1),beast.Ki+ticks*beast.Total(1)/100);
            }
            if (!TryGetComponent(out ContractPet pet))
            {
                if (id==0) return;
                pet = gameObject.AddComponent<ContractPet>();
            }
            pet.Bind(id);
        }

        public void EnterMap(string destination, bool starting = false)
        {
            Here = destination;
            _village = null;
            if (Here != "Map_Lang" || Profile.Step != Lesson.Complete) Profile.AtStation = false;
            if ((Home && !Profile.IsTrial) || Profile.Step != Lesson.Complete) Profile.LastVillage = 0;
            bool arrivedByBoat = _trip.HasValue;
            if (arrivedByBoat)
            {
                Profile.AtStation = _trip.Value == 0;
                if (!Profile.AtStation) Profile.LastVillage = _trip.Value;
                _trip = null;
                Vector3 landing = new Vector3(-6,0.85f,0);
                transform.position = landing;
                GetComponent<Rigidbody2D>().position = landing;
            }
            Lore = VillageLore.For(Profile.Local);
            LocationId = OriginRoute.Id(Profile, Here);
            var map = FindAnyObjectByType<MapInfo>();
            if (starting && RegionalMap.Install(map, Profile, Here))
            {
                transform.position = map.StartPosition;
                GetComponent<Rigidbody2D>().position = map.StartPosition;
            }
            if (Station)
            {
                map.gameObject.AddComponent<OriginStation>().Build(Data);
            }
            if (OriginRoute.IsField(Here) || Home || WorldAtlas.Number(Here)!=0)
                map.gameObject.AddComponent<OriginLandscape>().Build(this);
            string place = Station ? "Trạm Vân Môn" : Home ? "Nhà của " + Profile.Name : OriginRoute.Name(Profile.Local, Here);
            _hud.SetMapName(place);
            map.Setup(place, map.SafeZone, map.StartPosition, map.HeightRange);
            foreach (var enemy in FindObjectsByType<EnemyController>()) TrackEnemy(enemy);
            SetQuestMarker(map.GetComponentInChildren<RegionalMap>());
            if (Village)
            {
                _village = map.gameObject.AddComponent<OriginVillage>();
                _village.Build(this);
                float entry = Layout.Elder-2.45f;
                float x = arrivedByBoat ? Layout.Dock : starting && Profile.Step == Lesson.Elder ? entry : transform.position.x;
                var at = Layout.Standing(x);
                if (!arrivedByBoat && GetComponent<PlayerMotor2D>().IsFlying)
                    at.y = Mathf.Max(at.y,transform.position.y);
                transform.position = at;
                GetComponent<Rigidbody2D>().position = at;
                _village.GetComponent<MapInfo>().Setup(Lore.Name,true,Layout.Standing(entry),new Vector2(0.8f,14.5f));
            }
            if (Town || Here=="Map_W13")
            {
                bool town=Town;
                string who=town?"Trình Khải":"Dã Lang";
                var npc=new GameObject(who).AddComponent<SpriteRenderer>();
                npc.transform.SetParent(map.transform,false);
                npc.sprite=town ? Data.Elder : Data.Village(ElementType.Tho).mentor;
                if(!npc.sprite) npc.sprite=Data.Elder;
                npc.sortingOrder=8;
                float x=map.StartPosition.x+4;
                float y=map.StartPosition.y-.8f;
                Physics2D.SyncTransforms();
                foreach(var hit in Physics2D.RaycastAll(new Vector2(x,map.HeightRange.y),Vector2.down,map.HeightRange.y+6))
                    if(!hit.collider.isTrigger && !hit.rigidbody) {y=hit.point.y;break;}
                npc.transform.position=new Vector3(x,y+.9f,0);
                npc.transform.localScale=Vector3.one*(1.8f/npc.sprite.bounds.size.y);
                NpcIdle.Attach(npc);
                _huntNpc=npc.transform;
                WorldLabel.Create(_huntNpc,who,Vector3.up*1.45f/_huntNpc.localScale.y,Color.white,26);
            }
            if (Home)
            {
                var art = map.gameObject.AddComponent<OriginArt>();
                art.Paint(Profile.Local, Data.Element(Profile.Local).EnergyColor);
                var flag = new GameObject("Cờ " + Lore.Name).AddComponent<SpriteRenderer>();
                flag.transform.SetParent(map.transform, false);
                flag.transform.position = new Vector3(6.4f, 4.2f, 0);
                flag.sprite = art.Banner;
                flag.sortingOrder = 2;
                Profile.Grow(Now, Data);
            }
            foreach (MapExit exit in FindObjectsByType<MapExit>())
            {
                if (!Profile.IsTrial && Village && Profile.Local != Profile.Element && exit.TargetScene == "Map_Nha")
                {
                    exit.enabled = false;
                    foreach (var sign in exit.GetComponentsInChildren<TextMesh>(true)) sign.gameObject.SetActive(false);
                    WorldLabel.Create(exit.transform, "Về quê qua bến →", new Vector3(1.6f,2,0), Color.white, 23);
                }
                if (exit.name == "Exit_Cum2")
                {
                    if (Profile.CanEnterClusterTwo)
                        exit.Redirect("Cụm 2 • Thị Trấn Thác Bạc", OriginRoute.Town, "Exit_Nha");
                    else
                        exit.Redirect("Thác Bạc • Trả MQ-06 để mở", "", "");
                }
                else if (exit.TargetScene == "Map_Lang")
                    exit.Redirect(Lore.Name, exit.TargetScene, exit.TargetExit);
                else if (OriginRoute.IsField(exit.TargetScene) && exit.name != "Exit_MapAn")
                {
                    string prompt = exit.Kind == MapExitKind.Top ? "Bay lên • " : exit.name == "Exit_KheNut" ? "Khe nứt • " : "";
                    string hint = exit.Kind == MapExitKind.Door ? "\n[S] hoặc bấm vào để đi" : "";
                    exit.Redirect(prompt + OriginRoute.Name(Profile.Local, exit.TargetScene) + hint, exit.TargetScene, exit.TargetExit);
                }
            }
            _view.Rebuild();
            _counter.RefreshBag();
            Save();
        }

        private void Strike(Damageable target)
        {
            if (!Village || _village == null || Profile.Step != Lesson.Practice) return;
            int index = _village.IndexOf(target);
            if (index < 0) return;
            bool allowed = _village.Accepts(index, _focus.Chosen == target);
            if (!Profile.Strike(Lore, index, allowed)) return;
            _impact.Play(target.transform.position);
            if (Profile.Step == Lesson.Graduate) _view.Notify("Hoàn thành bài tập! Gặp " + Lore.Mentor + " để học ô 2.");
            Save();
        }

        public float ObjectiveX()
        {
            if (Profile.Step == Lesson.Complete) return CampaignX();
            if (Station) return 6.5f;
            if (Home) return Profile.Step == Lesson.Harvest ? -6.1f : 18f;
            if (!Village) return -10f;
            return Profile.Step switch
            {
                Lesson.Elder => Layout.Elder, Lesson.Inspect => Layout.First, Lesson.Collect => Layout.Second,
                Lesson.Practice => _village.PostX, Lesson.Valve => Layout.Valve, Lesson.Harvest => -10f,
                Lesson.Hunt => 40f, _ => Layout.Mentor
            };
        }

        public string Objective
        {
            get
            {
                if(Profile.Pass.Cave && !Profile.Pass.Reported)
                {
                    var pass=Profile.Pass;
                    return pass.Ready?"Trả MQ-12 cho Trình Khải tại Thác Bạc":$"Động Sau Thác • Cua {pass.Crabs}/10, Dơi {pass.Bats}/40, Thủ Lĩnh {(pass.Leader?1:0)}/1";
                }
                if(Profile.Pass.Training==3) return Profile.Pass.Kills<50?$"Đồng hành cùng Linh Thú {Profile.Pass.Kills}/50":"Thử Nhập Thể trong trận";
                if (Profile.Step == Lesson.Complete) return CampaignObjective();
                if (Station) return "Gặp Lâm Phong bên phải để chọn làng";
                if (Town) return "Cổng bên trái trở về " + OriginRoute.Name(Profile.Local, "Map_DuongMon");
                if (Home) return Profile.Step == Lesson.Harvest ? "Thu hoạch cây Linh Thảo" : "Ra cửa phải về " + Lore.Name;
                if (!Village)
                {
                    if (Here == "Map_CanhDong" && Profile.Step == Lesson.Hunt)
                        return $"{_firstPrey}  {Profile.Scorpions}/{Data.ScorpionGoal}\n{_secondPrey}  {Profile.Wolves}/{Data.WolfGoal}";
                    return Here == "Map_CanhDong" ? "Mép trái về " + Lore.Name : "Qua Cánh Đồng về " + Lore.Name;
                }
                return Profile.Step switch
                {
                    Lesson.Elder => "Gặp trưởng làng " + Lore.Elder,
                    Lesson.Inspect => Lore.ClueA, Lesson.Collect => Lore.ClueB,
                    Lesson.Mentor => "Đưa vật chứng cho " + Lore.Mentor,
                    Lesson.Practice => _village.Progress,
                    Lesson.Valve => "Mở van tưới vườn ươm",
                    Lesson.Graduate => "Gặp " + Lore.Mentor + " học chiêu 2",
                    Lesson.Harvest => "Qua mép trái về Nhà hái Linh Thảo",
                    Lesson.Report => "Trả MQ-01 tại " + Lore.Mentor,
                    Lesson.Hunt => "Ra mép phải đến " + OriginRoute.Name(Profile.Local, "Map_CanhDong"),
                    Lesson.Return => "Trả MQ-02 tại " + Lore.Mentor,
                    _ => "Gặp người coi bến hoặc đến Trạm Vân Môn"
                };
            }
        }

        public string Title => Profile.Pass.Cave && !Profile.Pass.Reported ? "MQ-12 • Bí mật sau màn thác" : Profile.Pass.Training==3 ? "KT-03 • Đồng hành" : Profile.Step == Lesson.Complete ? CampaignTitle : Station ? "Trạm Vân Môn" : Town ? "Cụm 2 • Thác Bạc" : Profile.Step switch
        {
            <= Lesson.Mentor => Lore.First,
            <= Lesson.Graduate => Lore.Second,
            <= Lesson.Report => "MQ-01   Dấu Ấn Thức Tỉnh",
            <= Lesson.Return => "MQ-02   Chuyến Tuần Tra Đầu",
            _ => Lore.Name
        };

        private bool Near(float x, float ground) =>
            Mathf.Abs(transform.position.x - x) < 1.75f && Mathf.Abs(transform.position.y - ground - 0.8f) < 1.8f;

        private Transform _huntNpc;
        public string ActionText()
        {
            if(_huntNpc && Near(_huntNpc.position.x,_huntNpc.position.y-.9f)) return _huntNpc.name;
            if (_mark != null && !Q.Defending && Near(_mark.position.x, _mark.position.y)) return _markName;
            if (Station) return Near(6.5f,0) ? "Lâm Phong" : Near(-3.3f,0) ? "Vân Chi" : "";
            if (Home)
            {
                if (Near(-6.1f, 0)) return "Hái Linh Thảo";
                if (Near(9.6f, 1.4f)) return "Rương cá nhân";
            }
            if (!Village) return "";
            bool At(float x) => Near(x,Layout.Height(x));
            switch (Profile.Step)
            {
                case Lesson.Inspect when At(Layout.First): return Lore.ClueA;
                case Lesson.Collect when At(Layout.Second): return Lore.ClueB;
                case Lesson.Valve when At(Layout.Valve): return "Mở van tưới";
                case Lesson.Practice when At(Layout.Mentor): return "Hồi KI luyện tập";
            }
            if (At(Layout.Elder)) return Lore.Elder;
            if (At(Layout.Mentor)) return Lore.Mentor;
            if (At(Layout.Smith)) return Lore.Smith;
            if (At(Layout.Shop)) return Lore.Shop;
            if (At(Layout.Courier)) return Lore.Courier;
            if (At(Layout.Dock)) return "Trạm Vân Môn";
            return "";
        }

        public void Interact()
        {
            if (!Available) return;
            string action = ActionText();
            if (action.Length == 0) return;
            if (_counter.Open) { _counter.Close(); return; }
            if (Profile.Step == Lesson.Complete && CampaignInteraction(action)) return;
            if (Station || Village && (action == Lore.Shop || action == Lore.Smith ||
                action == Lore.Courier || action == "Trạm Vân Môn"))
            {
                _counter.Show(action);
                return;
            }
            string message = Objective;
            Lesson step = Profile.Step;
            bool harvested = false;
            if (Home)
            {
                if (Near(9.6f, 1.4f)) { _view.ToggleChest(); return; }
                int count = Profile.Harvest(Now, Data);
                harvested = count > 0;
                message = count > 0 ? $"Đã hái {count} Linh Đan. Dùng phím H để hồi HP và KI." :
                    Profile.Ripe > 0 ? "Túi đầy. Cất bớt Linh Đan vào rương." :
                    $"Trái tiếp theo sau {Math.Max(0, Profile.GrowthFrom + Data.HarvestSeconds - Now)} giây.";
            }
            else if (action == Lore.Elder && Profile.Advance(Lesson.Elder)) message = Lore.Story;
            else if (action == Lore.ClueA && Profile.Advance(Lesson.Inspect)) message = "Tìm thấy dấu bùn đen rồi. " + Lore.ClueB;
            else if (action == Lore.ClueB && Profile.Advance(Lesson.Collect)) message = "Dấu vết không tự nhiên. Mang vật chứng về Đạo Sư " + Lore.Mentor + ".";
            else if (action == "Mở van tưới" && Profile.Advance(Lesson.Valve)) message = "Nước sạch đã đẩy bớt khí độc khỏi vườn. Báo lại Thanh Y.";
            else if (action == "Hồi KI luyện tập") { Stats.RestoreKi(Stats.MaxKi); message = Lore.Training; }
            else if (action == Lore.Mentor)
            {
                if ((step == Lesson.Report && !Profile.Inventory.Fits(Profile,OriginBag.Fruit,Data.FirstFruit)) ||
                    (step == Lesson.Return && !Profile.Inventory.Fits(Profile,OriginBag.Potion,Data.SecondPotions)))
                {
                    _view.Reply("Túi đầy. Hãy dọn một ô rồi quay lại nhận thưởng.");
                    return;
                }
                if (Profile.Advance(Lesson.Mentor)) message = Lore.Training;
                else if (Profile.Advance(Lesson.Graduate)) message = Profile.Harvested
                    ? "Đã khắc xong chiêu 2. Nói chuyện lần nữa để nhận phần thưởng."
                    : "Đã khắc xong chiêu 2. Về Nhà buộc hồn vào Cây Linh Thảo rồi quay lại gặp ta.";
                else if (Profile.Advance(Lesson.Report))
                {
                    Stats.GainTinh(Data.FirstTinh);
                    _wallet.Add(Data.FirstGold);
                    Profile.Crystals += Data.FirstCrystals;
                    Profile.Fruits += Data.FirstFruit;
                    message = $"MQ-01  +{Data.FirstGold} Vàng, +{Data.FirstTinh} TL/TN, 1 Linh Đan, 1 Tinh Thạch. Ngoài đồng đã có máu!";
                }
                else if (Profile.Advance(Lesson.Return))
                {
                    Stats.GainTinh(Data.SecondTinh);
                    _wallet.Add(Data.SecondGold);
                    Profile.Potions += Data.SecondPotions;
                    message = $"Mở Trạm Vân Môn và chiêu 3! +{Data.SecondGold} Vàng, +{Data.SecondTinh} TL/TN, {Data.SecondPotions} Dược Thủy.";
                }
            }
            if (Profile.Step != step && (step == Lesson.Collect || step == Lesson.Report || step == Lesson.Return)
                || Home && harvested)
                _collect.Play(transform.position + Vector3.up * 0.32f);
            SyncSlots();
            if (Home) _view.Status(message);
            else if (action==Lore.Elder || action==Lore.Mentor || action=="Hồi KI luyện tập")
                _view.Reply(step==Lesson.Elder && Profile.Step!=step ? "Mu bàn tay con đang nóng ran rồi... Làm ngay việc này: "+Lore.ClueA : message);
            else _view.Notify(message);
            Save();
        }

        private void RecordCombat(CharacterStats source, long amount)
        {
            if (amount > 0 && source != Stats) Profile.CombatUntil = Now + Data.CombatSeconds;
        }

        private void RecordAttack(CharacterStats source, long amount)
        {
            if (amount > 0 && source == Stats) Profile.CombatUntil = Now + Data.CombatSeconds;
        }

        public bool Board(ElementType? destination)
        {
            if (!Available || Profile.Step != Lesson.Complete || Now < Profile.CombatUntil) return false;
            string npc = ActionText();
            if (Station)
            {
                if (npc != "Lâm Phong" || !destination.HasValue || (uint)destination.Value >= 5) return false;
            }
            else if (!Village || npc != Lore.Courier && npc != "Trạm Vân Môn" ||
                destination.HasValue && (destination != Profile.Element || Profile.Local == Profile.Element)) return false;
            if (!MapTravel.Go(GetComponent<PlayerMotor2D>(), "Map_Lang")) return false;
            _trip = destination.HasValue ? (int)destination.Value + 1 : 0;
            _counter.Close();
            return true;
        }

        public string Buy(int id, bool crystal = false)
        {
            if (!Available || !Village) return "Hãy tới quầy hàng.";
            string npc = ActionText();
            if (npc != Lore.Smith && npc != Lore.Shop) return "Bạn đã rời quầy.";
            string error = Profile.Inventory.Buy(Profile, Data, _wallet, id, npc == Lore.Smith, crystal, Now);
            if (error == null) Save();
            return error;
        }

        public string Sell(int id,bool special=false)
        {
            if (!Available || !Village) return "Hãy tới quầy hàng.";
            string npc=ActionText();
            if (npc!=Lore.Smith && npc!=Lore.Shop) return "Bạn đã rời quầy.";
            string error=Profile.Inventory.Sell(Profile,Data,_wallet,id,special,Now);
            if (error==null) Save();
            return error;
        }

#if UNITY_EDITOR
        internal bool TrySample(CharacterItem item = null)
        {
            if (!Profile.IsTrial || Stats.IsDead || MapTravel.Busy) return false;
            if (item != null && !Profile.Inventory.ToggleSample(item)) return false;
            Profile.Inventory.Apply(Profile.Element, Stats, Data);
            GetComponent<CharacterEquipment>()?.SyncInventory(Profile);
            _counter.RefreshBag();
            return true;
        }
#endif

        public bool ToggleGear(int id, bool equip, bool? special = null)
        {
            if (Stats.IsDead || MapTravel.Busy || Now < Profile.CombatUntil || !Profile.Inventory.Change(Profile,id,equip,special)) return false;
            Profile.Inventory.Apply(Profile.Element, Stats, Data);
            GetComponent<CharacterEquipment>()?.SyncInventory(Profile);
            Save();
            return true;
        }

        public void Drink()
        {
            if (Stats.IsDead || MapTravel.Busy || Profile.Potions <= 0 || Now < Profile.NextPotion) return;
            Profile.Potions--;
            _lastPotionTick = Now;
            Profile.PotionEnd = Now + Data.PotionSeconds;
            Profile.NextPotion = Now + Data.PotionCooldown;
            Save();
        }

        private void Recover()
        {
            long now = Now;
            if (Stats.IsDead) { Profile.PotionEnd = 0; return; }
            long ticks = Math.Min(now, Profile.PotionEnd) - _lastPotionTick;
            if (ticks > 0)
            {
                _lastPotionTick = now;
                Stats.Heal(ticks * Data.PotionTick);
                Stats.RestoreKi(ticks * Data.PotionTick);
            }
            if (now < _nextRegen) return;
            _nextRegen = now + Data.RegenSeconds;
            int Recovery(int slot) => Profile.Inventory.SampleAt(slot)?.regen?.per10s ??
                (Profile.Inventory.Worn[slot] ? Data.Regen(OriginBag.GearId(Profile.Element, slot)) : 0);
            int hp = Recovery(1), ki = Recovery(3);
            if (hp > 0) Stats.Heal(hp);
            if (ki > 0) Stats.RestoreKi(ki);
        }

        public void Eat()
        {
            if (!Available || Profile.Fruits <= 0 || Now < Profile.CanEatAt) return;
            if (Stats.Hp == Stats.MaxHp && Stats.Ki == Stats.MaxKi) { _view.Status("HP và KI đã đầy."); return; }
            Profile.Fruits--;
            Profile.CanEatAt = Now + Data.FruitCooldown;
            Stats.Heal(Data.FruitHeal);
            Stats.RestoreKi(Data.FruitHeal);
            Save();
        }

        public void StoreFruit(bool deposit)
        {
            if (!Available || !Home || !Near(9.6f, 1.4f)) return;
            if (deposit && Profile.Fruits > 0 && Profile.StoredFruit < 99) { Profile.Fruits--; Profile.StoredFruit++; }
            else if (!deposit && Profile.StoredFruit > 0 && Profile.Fruits < 99 && Profile.Inventory.Fits(Profile,OriginBag.Fruit)) { Profile.StoredFruit--; Profile.Fruits++; }
            Save();
        }

        private void Update()
        {
            if (_leaving || Profile == null || MapTravel.Busy) return;
            Recover();
            if (Keyboard.current != null)
            {
                if (Keyboard.current.fKey.wasPressedThisFrame) _view.BeginInteraction();
                if (Keyboard.current.hKey.wasPressedThisFrame) Eat();
            }
            if (Time.unscaledTime >= _nextSave) Save();
        }

        public void Save()
        {
            if (_leaving || Profile == null) return;
            _nextSave = Time.unscaledTime + 5;
            Profile.Base = new StatSettings { BaseHp = Stats.BaseHp, BaseKi = Stats.BaseKi, BaseCongLuc = Stats.BaseCongLuc,
                BaseGiap = Stats.BaseGiap, BaseChiMang = Stats.BaseChiMang };
            Profile.Tl = Stats.TinhLuc;
            Profile.Tn = Stats.TinhNang;
            Profile.Gold = _wallet.Gold;
            Profile.Map = Stats.IsDead ? "Map_Nha" : Here;
            Profile.Hp = Stats.UnfusedHp;
            Profile.Ki = Stats.UnfusedKi;
            Profile.OpenedChests = MapMemory.SnapshotChests();
            if (_counter != null) _counter.RefreshBag();
            if (_persistent) Profile.Save();
        }

        public void Leave()
        {
            if (_leaving || MapTravel.Busy) return;
            Save();
            _leaving = true;
            SceneManager.LoadSceneAsync("Map_KhoiDau");
        }

        private void OnApplicationPause(bool pause) { if (pause) Save(); }
        private void OnApplicationQuit() => Save();
        private void OnDestroy()
        {
            if (_strike != null) _strike.DirectHit -= Strike;
            if (TryGetComponent<Damageable>(out var self)) self.HitBy -= RecordCombat;
        }
    }
}
