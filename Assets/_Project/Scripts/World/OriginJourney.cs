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
    public sealed class OriginJourney : MonoBehaviour
    {
        public OriginProfile Profile { get; private set; }
        public OriginSettings Data { get; private set; }
        public VillageLore Lore { get; private set; }
        public string Here => gameObject.scene.name;
        public bool Village => Here == "Map_Lang";
        public bool Home => Here == "Map_Nha";
        public static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        public CharacterStats Stats { get; private set; }
        private PlayerWallet _wallet;
        private HudController _hud;
        private OriginTracker _view;
        private OriginVillage _village;
        private PlayerFocus _focus;
        private MeleeStrikeSkill _strike;
        private OriginEffect _impact, _collect;
        private float _nextSave;
        private bool _persistent, _leaving;
        public bool Available => !MapTravel.Busy && !_leaving && !Stats.IsDead && !_hud.MenuOpen;

        public void Begin(OriginProfile profile, OriginSettings data, bool persistent = true)
        {
            Profile = profile;
            Data = data;
            Lore = VillageLore.For(profile.Element);
            _persistent = persistent;
            Stats = GetComponent<CharacterStatsComponent>().Stats;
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
            _impact = OriginEffect.Create(transform, data.Impact, 0.52f);
            _collect = OriginEffect.Create(transform, data.Collect, 0.65f);
            WorldLabel.Create(transform, profile.Name, Vector3.up * 1.15f, Color.white, 27);
            SyncSlots();
            EnterMap();
        }

        private void SyncSlots()
        {
            var slots = GetComponent<SkillUnlocks>();
            for (int n = 1; n <= SkillUnlocks.SlotCount; n++) slots.Set(n, n <= Profile.OpenSlots);
        }

        public void EnterMap()
        {
            _village = null;
            if (Village)
            {
                _hud.SetMapName(Lore.Name);
                _village = FindAnyObjectByType<MapInfo>().gameObject.AddComponent<OriginVillage>();
                _village.Build(this);
            }
            if (Home)
            {
                _hud.SetMapName("Nhà của " + Profile.Name);
                var map = FindAnyObjectByType<MapInfo>();
                var art = map.gameObject.AddComponent<OriginArt>();
                art.Paint(Profile.Element, Data.Element(Profile.Element).EnergyColor);
                var flag = new GameObject("Cờ " + Lore.Name).AddComponent<SpriteRenderer>();
                flag.transform.SetParent(map.transform, false);
                flag.transform.position = new Vector3(6.4f, 4.2f, 0);
                flag.sprite = art.Banner;
                flag.sortingOrder = 2;
                Profile.Grow(Now, Data);
            }
            if (Here == "Map_CanhDong")
            {
                foreach (var enemy in FindObjectsByType<EnemyController>())
                {
                    bool scorpion = enemy.Definition == Data.Scorpion;
                    if (!scorpion && enemy.Definition != Data.Wolf) continue;
                    var victim = enemy.GetComponent<Damageable>();
                    victim.HitBy += (source, amount) =>
                    {
                        if (source != Stats || amount <= 0 || !victim.Stats.IsDead) return;
                        if (Profile.CountKill(scorpion, Data))
                        {
                            if (Profile.Step == Lesson.Return) _view.Notify("Đủ số quái. Về gặp " + Lore.Mentor + " nhận thưởng.");
                            Save();
                        }
                    };
                }
            }
            foreach (MapExit exit in FindObjectsByType<MapExit>())
            {
                if (exit.TargetScene == "Map_Lang")
                    foreach (var label in exit.GetComponentsInChildren<TextMesh>(true))
                        label.text = label.text.Replace("Làng Tiền Tiêu", Lore.Name);
            }
            _view.Rebuild();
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
            if (Home) return Profile.Step == Lesson.Harvest ? -6.1f : 18f;
            if (!Village) return -10f;
            return Profile.Step switch
            {
                Lesson.Elder => 19.4f, Lesson.Inspect => 22.8f, Lesson.Collect => 27.7f,
                Lesson.Practice => _village.PostX, Lesson.Valve => 31f, Lesson.Harvest => -10f,
                Lesson.Hunt => 40f, Lesson.Complete => 8.9f, _ => 33.6f
            };
        }

        public string Objective
        {
            get
            {
                if (Home) return Profile.Step == Lesson.Harvest ? "Thu hoạch cây Linh Thảo" : "Ra cửa phải về " + Lore.Name;
                if (!Village)
                {
                    if (Here == "Map_CanhDong" && Profile.Step == Lesson.Hunt)
                        return $"Bọ Cạp Đất  {Profile.Scorpions}/{Data.ScorpionGoal}    Sói Non  {Profile.Wolves}/{Data.WolfGoal}";
                    return Here == "Map_CanhDong" ? "Đi về làng ở mép trái" : "Quay về Cánh Đồng rồi vào làng";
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
                    Lesson.Hunt => "Ra mép phải đến Cánh Đồng",
                    Lesson.Return => "Trả MQ-02 tại " + Lore.Mentor,
                    _ => "Hoàn thành • Đã học chiêu 3"
                };
            }
        }

        public string Title => Profile.Step switch
        {
            <= Lesson.Mentor => Lore.First,
            <= Lesson.Graduate => Lore.Second,
            <= Lesson.Report => "MQ-01   Dấu Ấn Thức Tỉnh",
            <= Lesson.Return => "MQ-02   Chuyến Tuần Tra Đầu",
            _ => "Đường tuần tra đã an toàn"
        };

        private bool Near(float x, float ground) =>
            Mathf.Abs(transform.position.x - x) < 1.75f && Mathf.Abs(transform.position.y - ground - 0.8f) < 1.8f;

        public string ActionText()
        {
            if (Home)
            {
                if (Near(-6.1f, 0)) return "Hái Linh Thảo";
                if (Near(9.6f, 1.4f)) return "Rương cá nhân";
            }
            if (!Village) return "";
            switch (Profile.Step)
            {
                case Lesson.Inspect when Near(22.8f, 0.25f): return Lore.ClueA;
                case Lesson.Collect when Near(27.7f, 0.5f): return Lore.ClueB;
                case Lesson.Valve when Near(31, 1.8f): return "Mở van tưới";
                case Lesson.Practice when Near(33.6f, 1.8f): return "Hồi KI luyện tập";
            }
            if (Near(19.4f, 1.6f)) return Lore.Elder;
            if (Near(33.6f, 1.8f)) return Lore.Mentor;
            if (Near(-4.4f, 0)) return Lore.Smith;
            if (Near(3.4f, 0)) return Lore.Shop;
            if (Near(15f, 1.6f)) return Lore.Courier;
            if (Near(8.9f, 0)) return "Trạm Vân Môn";
            return "";
        }

        public void Interact()
        {
            if (!Available) return;
            string action = ActionText();
            if (action.Length == 0) return;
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
            else if (action == Lore.ClueA && Profile.Advance(Lesson.Inspect)) message = "Có dấu vết ở đầu cầu bên kia. " + Lore.ClueB;
            else if (action == Lore.ClueB && Profile.Advance(Lesson.Collect)) message = "Mang vật chứng đến Đạo Sư " + Lore.Mentor + ".";
            else if (action == "Mở van tưới" && Profile.Advance(Lesson.Valve)) message = "Nước đã về vườn. Báo lại Thanh Y.";
            else if (action == "Hồi KI luyện tập") { Stats.RestoreKi(Stats.MaxKi); message = Lore.Training; }
            else if (action == Lore.Mentor)
            {
                if (Profile.Advance(Lesson.Mentor)) message = Lore.Training;
                else if (Profile.Advance(Lesson.Graduate)) message = Profile.Harvested
                    ? "Đã học chiêu 2. Nói chuyện lần nữa để nhận thưởng."
                    : "Đã học chiêu 2. Về Nhà hái Linh Thảo rồi quay lại gặp ta.";
                else if (Profile.Advance(Lesson.Report))
                {
                    Stats.GainTinh(Data.FirstTinh);
                    _wallet.Add(Data.FirstGold);
                    Profile.Crystals += Data.FirstCrystals;
                    Profile.Fruits += Data.FirstFruit;
                    message = $"MQ-01  +{Data.FirstGold} Vàng, +{Data.FirstTinh} TL/TN, 1 Linh Đan, 1 Tinh Thạch. Ra đồng tuần tra!";
                }
                else if (Profile.Advance(Lesson.Return))
                {
                    Stats.GainTinh(Data.SecondTinh);
                    _wallet.Add(Data.SecondGold);
                    Profile.Potions += Data.SecondPotions;
                    message = $"Đã học chiêu 3! +{Data.SecondGold} Vàng, +{Data.SecondTinh} TL/TN, {Data.SecondPotions} Dược Thủy.";
                }
            }
            else if (action == "Trạm Vân Môn") message = step == Lesson.Complete ? "Tuyến liên làng sẽ mở ở phần tiếp theo." : "Hoàn thành MQ-02 để thông đường tới bến.";
            else if (action == Lore.Shop || action == Lore.Smith || action == Lore.Courier) message = action + " • " + Objective;
            if (Profile.Step != step && (step == Lesson.Collect || step == Lesson.Report || step == Lesson.Return)
                || Home && harvested)
                _collect.Play(transform.position + Vector3.up * 0.32f);
            SyncSlots();
            _view.Notify(message);
            Save();
        }

        public void Eat()
        {
            if (!Available || Profile.Fruits <= 0 || Now < Profile.CanEatAt) return;
            if (Stats.Hp == Stats.MaxHp && Stats.Ki == Stats.MaxKi) { _view.Notify("HP và KI đã đầy."); return; }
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
            else if (!deposit && Profile.StoredFruit > 0 && Profile.Fruits < 99) { Profile.StoredFruit--; Profile.Fruits++; }
            Save();
        }

        private void Update()
        {
            if (_leaving || Profile == null || MapTravel.Busy) return;
            if (Keyboard.current != null)
            {
                if (Keyboard.current.fKey.wasPressedThisFrame) Interact();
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
            Profile.Hp = Stats.IsDead ? -1 : Stats.Hp;
            Profile.Ki = Stats.Ki;
            Profile.OpenedChests = MapMemory.SnapshotChests();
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
        private void OnDestroy() { if (_strike != null) _strike.DirectHit -= Strike; }
    }
}
