using MaPhap.Server.Commerce;
using System;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Stats;

namespace MaPhap.Core
{
    [Serializable]
    public sealed class OriginBag
    {
        // 0–19: bốn món cho mỗi hệ theo thứ tự ElementType. 27–28: hàng khóa dùng Tinh Thạch.
        public const int Capacity = 30, Maximum = 80, Orb = 20, Potion = 21, Guard = 25, Hammer = 26, Fruit = 29;
        public int[] Counts = new int[Fruit];
        public bool[] Worn = new bool[5];
        public const int BoundArmor = 30, BoundAttack = 31, BoundOrb = 32;
        public const int AwakenedContract = 42;
        [UnityEngine.SerializeField] private bool _hasContract;
        [UnityEngine.SerializeField] private int _activeContract;
        public int ActiveContract => OwnsPet(_activeContract) ? _activeContract : 0;
        public bool OwnsPet(int id) => id == AwakenedContract && _hasContract;

        public void UnlockPet(int id)
        {
            if (id == AwakenedContract) _hasContract = true;
        }

        public bool TogglePet(int id)
        {
            if (!OwnsPet(id)) return false;
            _activeContract = ActiveContract == id ? 0 : id;
            return true;
        }

        public const int FirstGem = 33, LastGem = 41;
        private static readonly string[] GemNames =
        {
            "Đá Vàng", "Đá Tinh Năng", "Đá Hút HP", "Đá Hút KI", "Đá Phản Đòn",
            "Đá Sức Đánh", "Đá Sinh Lực", "Đá Nội Lực", "Đá Phòng Thủ"
        };
        [UnityEngine.SerializeField] private int[] _gems;
        private int[] Gems
        {
            get
            {
                if (_gems == null || _gems.Length != GemNames.Length)
                    Array.Resize(ref _gems, GemNames.Length);
                return _gems;
            }
        }

        internal void UndoGem(int id) => Gems[id-FirstGem]--;

        public bool GiveDrop(OriginProfile profile, int id)
        {
            if (!(id is >= 0 and <= Orb or >= 22 and <= Hammer or >= FirstGem and <= LastGem)
                || !Fits(profile, id)) return false;
            if (id >= FirstGem) Gems[id - FirstGem]++;
            else Counts[id]++;
            return true;
        }

#if UNITY_EDITOR
        // Các ô mẫu chỉ tồn tại trong phiên Hào Test.
        [NonSerialized] private CharacterItem[] _trialWorn;

        internal bool ToggleSample(CharacterItem item)
        {
            if (item == null || item.GearSlot < 0 || Array.IndexOf(TrialSamples, item.id) < 0) return false;
            _trialWorn ??= new CharacterItem[6];
            int slot = item.GearSlot;
            _trialWorn[slot] = _trialWorn[slot] == item ? null : item;
            return true;
        }

        [NonSerialized] private int[] _trialSamples;
        internal int[] TrialSamples
        {
            get => _trialSamples ?? Array.Empty<int>();
            set
            {
                _trialSamples = value;
                if (_trialWorn == null) return;
                for (int i = 0; i < _trialWorn.Length; ++i)
                    if (_trialWorn[i] != null && Array.IndexOf(value, _trialWorn[i].id) < 0)
                        _trialWorn[i] = null;
            }
        }
#endif
        internal CharacterItem SampleAt(int slot)
        {
#if UNITY_EDITOR
            if (slot >= 0 && slot < 6) return _trialWorn?[slot];
#endif
            return null;
        }

        public int AdditionalSlots;
        public int Size
        {
            get
            {
                int slots = Capacity + AdditionalSlots;
#if UNITY_EDITOR
                slots += TrialSamples.Length;
#endif
                return Math.Min(Maximum, slots);
            }
        }
        [UnityEngine.SerializeField] private int[] _boundStones;
        public int[] BoundStones
        {
            get
            {
                if (_boundStones == null || _boundStones.Length != 3) Array.Resize(ref _boundStones,3);
                return _boundStones;
            }
        }
        // Mỗi ô có tối đa một món thực hành. Các bản mua thêm luôn là +0, tự do.
        public int BoundMask, UpgradedMask, StoredMask;
        public bool Special(int slot) => ((BoundMask | UpgradedMask) & (1 << slot)) != 0;
        public bool Upgraded(int slot) => (UpgradedMask & ~StoredMask & (1 << slot)) != 0;
        public bool ReadyForForge => Worn[0] && Worn[1] && Worn[2] && Worn[3] &&
            (UpgradedMask & ~StoredMask & 15) != 0;
        public long Day;
        public int Guards, Hammers;

        public static string Set(ElementType type) => type switch
        {
            ElementType.Kim => "Vân Đồng", ElementType.Moc => "Diệp Bì", ElementType.Thuy => "Triều Lam",
            ElementType.Hoa => "Hồng Nham", _ => "Sơn Giáp"
        };

        public static string Name(int id)
        {
            if (id == AwakenedContract) return "Khế Ước Huyền Thú Thức Tỉnh";
            if (id >= FirstGem && id <= LastGem) return GemNames[id - FirstGem];
            if (id >= BoundArmor) return Name(id-8) + " (khóa)";
            if (id < Orb)
            {
                string slot = (id % 4) switch { 0 => "Áo", 1 => "Quần", 2 => "Găng", _ => "Giày" };
                return slot + " " + Set((ElementType)(id/4));
            }
            return id switch
            {
                Orb => "Ngọc Tinh Cầu", Potion => "Dược Thủy Sơ Cấp", 22 => "Đá Hộ Thể",
                23 => "Đá Chiến Thần", 24 => "Đá Tinh Tú", Guard => "Đá Bảo Vệ", Hammer => "Búa Đục Lỗ",
                27 => "Đá Bảo Vệ (khóa)", 28 => "Búa Đục Lỗ (khóa)", _ => "Linh Đan"
            };
        }

        public static string Detail(int id, OriginSettings data, bool upgraded = false)
        {
            if (id == AwakenedContract) return "Pet đồng hành • Vĩnh viễn";
            if (id >= FirstGem && id <= LastGem) return "Đá khảm trang bị";
            if (id >= BoundArmor) return Detail(id-8, data);
            if (id < Orb)
            {
                int value = Power(id, data, upgraded);
                return (id % 4) switch
                {
                    0 => $"+{value} Giáp", 1 => $"+{value} HP • hồi {data.Regen(id)} HP/10s",
                    2 => $"+{value} Công Lực", _ => $"+{value} KI • hồi {data.Regen(id)} KI/10s"
                };
            }
            return id switch
            {
                Orb => $"+{data.Power(id)}% Chí mạng", Potion => $"+{data.PotionTick} HP và KI/s trong {data.PotionSeconds}s",
                22 => "Nâng áo, quần", 23 => "Nâng găng, giày", 24 => "Nâng Ngọc Tinh Cầu",
                Guard or 27 => "Bảo vệ khi nâng +4, +5", Hammer or 28 => "Mở lỗ khảm",
                _ => $"+{data.FruitHeal} HP và KI"
            };
        }

        private static int Power(int id, OriginSettings data, bool upgraded) =>
            (data.Power(id) * (upgraded ? 100 + data.UpgradePercent : 100) + 50) / 100;

        public string Label(int id, bool special)
        {
            if (!special || id >= Orb) return Name(id);
            int bit = 1 << (id%4);
            return Name(id) + ((UpgradedMask & bit) != 0 ? " +1" : "") + ((BoundMask & bit) != 0 ? " (khóa)" : "");
        }

        public int Count(OriginProfile p, int id)
        {
#if UNITY_EDITOR
            if (id > AwakenedContract && p.IsTrial) return Array.IndexOf(TrialSamples, id) >= 0 ? 1 : 0;
#endif
            return id >= AwakenedContract ? (OwnsPet(id) ? 1 : 0) : id >= FirstGem ? Gems[id - FirstGem] : id >= BoundArmor ? BoundStones[id-BoundArmor] : id == Fruit ? p.Fruits : id == Potion ? p.Potions : Counts[id];
        }

        public int Used(OriginProfile p)
        {
            int used = 0;
#if UNITY_EDITOR
            if (p.IsTrial) used += TrialSamples.Length;
#endif
            for (int i=0; i<=LastGem; i++)
            {
                int n = Count(p,i);
                used += i <= Orb ? n : (n+98)/99;
            }
            return used;
        }

        public bool Fits(OriginProfile p, int id, int amount = 1)
        {
            if (id <= Orb) return Used(p)+amount <= Size;
            int count = Count(p,id);
            return Used(p) + (count+amount+98)/99 - (count+98)/99 <= Size;
        }

        public static bool Served(OriginProfile p) => VillageShop.Serves(p.Element, p.Local, p.AtStation);

        public int BoughtToday(int id, long now) => Day != VillageShop.TradingDay(now) ? 0 : id == Guard ? Guards : Hammers;

        public string Buy(OriginProfile p, OriginSettings data, PlayerWallet wallet, int id, bool smith, bool crystal, long now)
        {
            if (!Served(p)) return "Chỉ bán cho người trong làng.";
            if (now < p.CombatUntil) return "Đang giao chiến.";
            if (!VillageShop.Offers(p.Local, id, smith, crystal, Orb, Guard, Hammer)) return "Quầy này không bán món đó.";
            int item = crystal ? id+2 : id;
            if (!Fits(p,item)) return "Túi đã đầy.";
            if (crystal)
            {
                int cost = data.CrystalPrice(id);
                if (p.Crystals < cost) return $"Thiếu {cost-p.Crystals} Tinh Thạch.";
                p.Crystals -= cost;
            }
            else
            {
                if (id >= Guard && BoughtToday(id,now) >= data.Limit(id)) return "Hết lượt mua bằng Vàng hôm nay.";
                int cost = data.Price(id);
                if (!wallet.Spend(cost)) return $"Thiếu {cost-wallet.Gold:N0} Vàng để mua {Name(id)}.";
                long today = VillageShop.TradingDay(now);
                if (Day != today) { Day = today; Guards = Hammers = 0; }
                if (id == Guard) Guards++;
                if (id == Hammer) Hammers++;
            }
            if (item == Potion) p.Potions++;
            else Counts[item]++;
            return null;
        }

        // Không gộp món thực hành với bản mua thêm dù cùng mã.
        public bool HasStoredGear(OriginProfile p,int id) => id>=0 && id<Orb &&
            id/4==(int)p.Element && (StoredMask & (1<<(id%4)))!=0;

        public int Transferable(OriginProfile p,int id,bool special)
        {
            if (id<0 || id>Hammer) return 0;
            int count=Count(p,id);
            bool stored=HasStoredGear(p,id);
            if (!special) return Math.Max(0,count-(stored ? 1 : 0));
            if (!stored || count<1 || (BoundMask & (1<<(id%4)))!=0) return 0;
            return 1;
        }

        public string Sell(OriginProfile p,OriginSettings data,PlayerWallet wallet,int id,bool special,long now)
        {
            if (!Served(p)) return "Hãy về quầy hàng ở quê.";
            if (now<p.CombatUntil) return "Đang giao chiến.";
            if (Transferable(p,id,special)==0) return "Món này đã khóa hoặc không còn trong túi.";
            if (special && p.Step==Lesson.Complete && p.Quests.Stage==Chapter.Forge)
                return "Hãy trả MQ-04 trước khi bán món đang rèn.";
            int value=data.ResalePrice(id);
            if (value<=0 || wallet.Gold>long.MaxValue-value) return "Không thể nhận thêm Vàng.";
            if (special)
            {
                int bit=1<<(id%4);
                StoredMask &= ~bit;
                UpgradedMask &= ~bit;
            }
            if (id==Potion) p.Potions--;
            else Counts[id]--;
            wallet.Add(value);
            return null;
        }

        public static int GearId(ElementType type, int slot) => slot == 4 ? Orb : (int)type*4+slot;

        public bool Change(OriginProfile p, int id, bool equip, bool? special = null)
        {
            if (id < 0 || id > Orb || id != Orb && id/4 != (int)p.Element) return false;
            int slot = id == Orb ? 4 : id%4;
            if (Worn[slot] == equip || (equip ? Counts[id] == 0 : !Fits(p,id))) return false;
            int bit = 1 << slot;
            if (Special(slot))
            {
                bool stored = (StoredMask & bit) != 0;
                if (equip)
                {
                    bool takeSpecial = special ?? stored;
                    if (takeSpecial && !stored || !takeSpecial && Counts[id] <= (stored ? 1 : 0)) return false;
                    if (takeSpecial) StoredMask &= ~bit;
                }
                else StoredMask |= bit;
            }
            Counts[id] += equip ? -1 : 1;
            Worn[slot] = equip;
            return true;
        }

        public void Apply(ElementType type, CharacterStats stats, OriginSettings data)
        {
            int Value(int slot)
            {
                var item = SampleAt(slot);
                if (item == null) return Worn[slot] ? Power(GearId(type,slot),data,Upgraded(slot)) : 0;
                return slot switch
                {
                    0 => item.stats.armor, 1 => item.stats.hp, 2 => item.stats.attack,
                    3 => item.stats.ki, _ => item.critPercent
                };
            }
            stats.SetGear(Value(0),Value(1),Value(2),Value(3),Value(4));
        }
    }
}
