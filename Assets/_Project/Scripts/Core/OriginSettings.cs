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
        public Clip Landmark(ElementType type) => _effects[(int)type];
        public Clip Impact => _effects[5];
        public Clip Collect => _effects[6];
        [SerializeField] private ElementDefinition[] _elements;
        [SerializeField] private Sprite _portrait, _hills, _dummy, _elder;
        [SerializeField] private EnemyDefinition _scorpion, _wolf;
        [SerializeField] private int _scorpionGoal = 30, _wolfGoal = 20;
        [SerializeField] private int _harvestSeconds = 120, _capacity = 5;
        [SerializeField] private int _fruitHeal = 500, _fruitCooldown = 10;
        [SerializeField] private int _firstGold = 200, _firstTinh = 500, _firstCrystals = 1, _firstFruit = 1;
        [SerializeField] private int _secondGold = 400, _secondTinh = 2000, _secondPotions = 2;
        [SerializeField] private int _dummyHp = 1000000;
        public ElementDefinition Element(ElementType type) => _elements[(int)type];
        public Sprite Portrait => _portrait;
        public Sprite Hills => _hills;
        public Sprite Dummy => _dummy;
        public Sprite Elder => _elder;
        public int DummyHp => _dummyHp;
        public EnemyDefinition Scorpion => _scorpion;
        public EnemyDefinition Wolf => _wolf;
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
