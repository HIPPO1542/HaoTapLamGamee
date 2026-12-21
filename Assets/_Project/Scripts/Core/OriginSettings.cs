using UnityEngine;
using MaPhap.Elements;
using MaPhap.Enemies;

namespace MaPhap.Core
{
    [CreateAssetMenu(menuName = "MaPhap/Khởi đầu")]
    public sealed class OriginSettings : ScriptableObject
    {
        [System.Serializable]
        public struct Clip
        {
            public Sprite sheet;
            public Vector2Int size;
            public int frames, fps;
        }

        [SerializeField] private Clip[] _effects;
        [System.Serializable]
        public struct VillageSprites
        {
            public Sprite panorama, smith, shop, landmark, hall, tree, prop, elder, mentor;
        }
        [SerializeField] private VillageSprites[] _villages;
        [SerializeField] private Sprite _ferry, _bamboo, _well;
        public Sprite Well => _well;
        public VillageSprites Village(ElementType type) => _villages[(int)type];
        public Sprite Ferry => _ferry;
        public Sprite Bamboo => _bamboo;
        public Clip Impact => _effects[0];
        public Clip Collect => _effects[1];
        [SerializeField] private ElementDefinition[] _elements;
        [SerializeField] private Sprite _portrait, _hills, _dummy, _elder;
        [SerializeField] private EnemyDefinition _scorpion, _wolf;
        [SerializeField] private int _scorpionGoal = 30, _wolfGoal = 20;
        [SerializeField] private int _harvestSeconds = 120, _capacity = 5;
        [SerializeField] private int _fruitHeal = 500, _fruitCooldown = 10;
        [SerializeField] private int _firstGold = 200, _firstTinh = 500, _firstCrystals = 1, _firstFruit = 1;
        [SerializeField] private int _secondGold = 400, _secondTinh = 2000, _secondPotions = 2;
        [SerializeField] private int _dummyHp = 1000000;
        [SerializeField] private int[] _prices = { 2000,2000,3000,2000,5000,100,15000,15000,15000,150000,300000 };
        [SerializeField] private int[] _gear = { 5,300,16,250, 5,318,14,250, 5,300,15,265, 5,282,16,250, 5,300,15,235, 1 };
        [SerializeField] private int[] _hpTick = { 15,16,15,14,15 }, _kiTick = { 15,15,16,15,14 };
        [SerializeField] private int _potionTick = 60, _potionSeconds = 10, _potionCooldown = 3;
        [SerializeField] private int _combatSeconds = 10, _regenSeconds = 10;
        [SerializeField] private int _guardLimit = 5, _hammerLimit = 2, _guardCrystals = 2, _hammerCrystals = 15;
        [SerializeField, Range(0,100)] private int _resalePercent = 20, _tradeTax = 5;
        [SerializeField] private int _itemTradeFee = 500;
        public int ResalePrice(int id) => Price(id)*_resalePercent/100;
        public int TradeTax => _tradeTax;
        public int ItemTradeFee => _itemTradeFee;
        public int Price(int id) => _prices[id < 20 ? id % 4 : id - 16];
        public int Power(int id) => _gear[id];
        public int Regen(int id) => id % 4 == 1 ? _hpTick[id/4] : _kiTick[id/4];
        public int PotionTick => _potionTick;
        public int PotionSeconds => _potionSeconds;
        public int PotionCooldown => _potionCooldown;
        public int CombatSeconds => _combatSeconds;
        public int RegenSeconds => _regenSeconds;
        public int Limit(int id) => id == OriginBag.Guard ? _guardLimit : _hammerLimit;
        public int CrystalPrice(int id) => id == OriginBag.Guard ? _guardCrystals : _hammerCrystals;
        public ElementDefinition Element(ElementType type) => _elements[(int)type];
        public Sprite Portrait => _portrait;
        public Sprite Hills => _hills;
        public Sprite Dummy => _dummy;
        public Sprite Elder => _elder;
        public int DummyHp => _dummyHp;
        public EnemyDefinition Scorpion => _scorpion;
        public EnemyDefinition Wolf => _wolf;
        [System.Serializable]
        public struct Hunt
        {
            public EnemyDefinition forest, road, elite, boss;
        }
        [SerializeField] private Hunt[] _hunts;
        [SerializeField] private int _forestGoal = 50, _fangInterval = 5, _roadGoal = 80, _eliteGoal = 5;
        [SerializeField] private int _retryGoal = 10, _practiceStones = 2, _practiceFee = 2000;
        [SerializeField] private int _practiceBudget = 9000, _practiceChance = 90, _upgradePercent = 8;
        [SerializeField] private int _guardGoal = 10, _denThreshold = 15000000;
        [SerializeField] private int[] _bridgeThreshold = { 1000000, 4000000, 9000000 };
        [SerializeField] private int[] _bridgeTinh = { 900000, 1500000, 2500000 };
        [SerializeField] private int[] _questGold = { 600, 800, 1000, 1200 };
        [SerializeField] private int[] _questTinh = { 8000, 25000, 60000, 150000 };
        public Hunt Targets(ElementType type) => _hunts[(int)type];
        public int ForestGoal => _forestGoal;
        public int FangInterval => _fangInterval;
        public int RoadGoal => _roadGoal;
        public int EliteGoal => _eliteGoal;
        public int RetryGoal => _retryGoal;
        public int PracticeStones => _practiceStones;
        public int PracticeFee => _practiceFee;
        public int PracticeBudget => _practiceBudget;
        public int PracticeChance => _practiceChance;
        public int UpgradePercent => _upgradePercent;
        public int GuardGoal => _guardGoal;
        public int DenThreshold => _denThreshold;
        public int BridgeThreshold(Bridge stage) => _bridgeThreshold[(int)stage];
        public int BridgeTinh(Bridge stage) => _bridgeTinh[(int)stage];
        public int QuestGold(Chapter stage) => _questGold[(int)stage];
        public int QuestTinh(Chapter stage) => _questTinh[(int)stage];

        public int ScorpionGoal => _scorpionGoal;
        public int WolfGoal => _wolfGoal;
        public int HarvestSeconds => Mathf.Max(1, _harvestSeconds);
        public int Capacity => _capacity;
        public int FruitHeal => _fruitHeal;
        public int FruitCooldown => _fruitCooldown;
        public int FirstGold => _firstGold;
        public int FirstTinh => _firstTinh;
        public int FirstCrystals => _firstCrystals;
        public int FirstFruit => _firstFruit;
        public int SecondGold => _secondGold;
        public int SecondTinh => _secondTinh;
        public int SecondPotions => _secondPotions;
    }
}
