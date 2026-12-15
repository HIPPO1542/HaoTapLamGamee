using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Đang có buff ô 5: mảnh năng lượng của hệ vọt thẳng từ chân lên, thay cho vòng quanh người.</summary>
    public class RisingMotes : MonoBehaviour
    {
        private const float Every = 0.07f;

        private Sprite _sprite;
        private float _next;

        public void Show(Sprite sprite) => _sprite = sprite;

        private void Update()
        {
            if (_sprite == null || Time.time < _next) return;
            _next = Time.time + Every;
            Vector2 at = (Vector2)transform.position + new Vector2(Random.Range(-0.6f, 0.6f), -0.7f);
            SpriteRenderer sr = FadeOut.Spawn("Skill5_Mote", _sprite, at, Color.white, 0.38f, Random.value < 0.5f ? 8 : 12);
            sr.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            sr.transform.localScale = Vector3.one * (Random.Range(0.3f, 0.5f) / Mathf.Max(0.1f, sr.sprite.bounds.size.x));
            sr.gameObject.AddComponent<Drift>().Velocity = new Vector2(0f, Random.Range(3.5f, 5.5f));
        }
    }
}
