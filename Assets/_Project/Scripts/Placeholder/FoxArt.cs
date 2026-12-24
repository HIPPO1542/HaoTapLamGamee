namespace MaPhap.Placeholder
{
    internal sealed class FoxArt
    {
        private readonly UnityEngine.Sprite[] _frames;
        internal FoxArt(int tier) => _frames = BeastArt.Frames(4, tier);

        internal UnityEngine.Sprite Pose(float time, float sinceHit)
        {
            if (sinceHit < .24f) return _frames[sinceHit < .055f || sinceHit > .19f ? 2 : 3];
            return _frames[(int)(time * 4f) % 2];
        }
    }
}
