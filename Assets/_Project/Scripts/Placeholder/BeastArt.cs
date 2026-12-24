using UnityEngine;

namespace MaPhap.Placeholder
{
    // Bốn bậc cho từng loài, mỗi bậc một hàng bốn tư thế nhìn sang phải.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class BeastArt : ScriptableObject
    {
        [SerializeField] private Sprite[] _poses;
        private static BeastArt _book;
        private readonly Sprite[][] _rows = new Sprite[20][];

        public static Sprite[] Frames(int kind, int stage)
        {
            if (!_book) _book = Resources.Load<BeastArt>("BeastArt");
            int index = kind * 4 + stage;
            if (_book._rows[index] == null)
            {
                var poses = new Sprite[4];
                System.Array.Copy(_book._poses, index * 4, poses, 0, poses.Length);
                _book._rows[index] = poses;
            }
            return _book._rows[index];
        }
    }
}
