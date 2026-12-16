using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Đang có buff ô 5: mảnh năng lượng của hệ vọt thẳng từ chân lên, thay cho vòng quanh người.</summary>
    public class RisingMotes : MonoBehaviour
    {
        private const float Every = 0.24f;

        private Sprite _sprite;
        private float _next, _size = 1f, _every = Every;

        public void Show(Sprite sprite, int level)
        {
            _sprite = sprite;
            _size = SkillLook.Size(level);
            _every = Every / (1f + 0.6f * SkillLook.Tier(level));
        }

        private void Update()
        {
            if (_sprite == null || Time.time < _next) return;
            _next = Time.time + _every;
            Vector2 at = (Vector2)transform.position + new Vector2(Random.Range(-0.6f, 0.6f), -0.7f);
            SpriteRenderer sr = FadeOut.Spawn("Skill5_Mote", _sprite, at, Color.white, 0.32f, 4);
            sr.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            sr.transform.localScale = Vector3.one * (Random.Range(0.2f, 0.32f) * _size / Mathf.Max(0.1f, sr.sprite.bounds.size.x));
            sr.gameObject.AddComponent<Drift>().Velocity = new Vector2(0f, Random.Range(3.5f, 5.5f));
        }
    }
}
