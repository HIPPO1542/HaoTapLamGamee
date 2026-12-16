using MaPhap.Combat;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Một cụm nhỏ trên mục tiêu chính. Không nhân số hạt theo số quái trúng đòn.</summary>
    public class ElementBurst : MonoBehaviour
    {
        private const int Count = 6;
        private readonly SpriteRenderer[] _pieces = new SpriteRenderer[Count];
        private float _size = 1f;
        private Damageable _target;
        private ElementDefinition _element;
        private float _age;

        public static void Show(ElementDefinition element, Damageable target, int level)
        {
            if (element.ShotFrames == null || element.ShotFrames.Length == 0) return;
            var burst = new GameObject("Skill4_Burst").AddComponent<ElementBurst>();
            burst._target = target;
            burst._element = element;
            burst._size = SkillLook.Size(level);
            for (int i = 0; i < Count; i++)
            {
                var piece = new GameObject("Spark").AddComponent<SpriteRenderer>();
                piece.transform.SetParent(burst.transform, false);
                piece.sortingOrder = 4;
                piece.enabled = false;
                burst._pieces[i] = piece;
            }
        }

        private void LateUpdate()
        {
            _age += Time.deltaTime;
            if (_age >= 0.92f || !SkillTargets.IsFoe(_target))
            {
                Destroy(gameObject);
                return;
            }
            transform.position = _target.transform.position;
            Sprite[] frames = _element.ShotFrames;
            for (int i = 0; i < Count; i++)
            {
                int side = i % 2 == 0 ? 1 : -1;
                int pair = i / 2;
                float t = (_age - 0.065f * pair) / 0.78f;
                var sr = _pieces[i];
                sr.enabled = t >= 0 && t < 1;
                if (!sr.enabled) continue;
                sr.sprite = frames[(i + (int)(_age * 16)) % frames.Length];
                float size = 0.44f - 0.06f * pair;
                float x, y, angle;
                switch (_element.Type)
                {
                    case ElementType.Moc:
                        float spin = t * 5f + pair * 1.9f;
                        x = side * Mathf.Cos(spin) * 0.84f;
                        y = -0.55f + t * 1.96f;
                        angle = 90 + side * Mathf.Sin(spin) * 60;
                        break;
                    case ElementType.Thuy:
                        // Từng cặp giọt sáng hội tụ vào đối thủ khi mưa bắt đầu.
                        float fall = Mathf.Clamp01(t * 1.9f);
                        x = side * (1.2f - 0.25f * pair) * (1 - fall);
                        y = 3.15f * (1 - fall);
                        angle = -90 - side * (20 - pair * 4);
                        size *= 1 - fall * fall;
                        break;
                    case ElementType.Hoa:
                        float distance = 1 - (1 - t) * (1 - t);
                        x = side * (0.7f + pair * 0.43f) * distance;
                        y = -0.32f + (2.3f - pair * 0.54f) * distance;
                        angle = 90 - side * (17 + pair * 16);
                        break;
                    default:
                        x = side * (0.8f + pair * 0.5f) * t;
                        y = -0.5f + (6.5f - pair * 1.15f) * t - 6.8f * t * t;
                        angle = side * (180 + 210 * t);
                        size *= 0.78f;
                        break;
                }
                sr.transform.localPosition = new Vector3(x, y) * _size;
                sr.transform.localRotation = Quaternion.Euler(0, 0, angle);
                sr.transform.localScale = Vector3.one * (size * _size);
                sr.color = new Color(1, 1, 1, Mathf.Clamp01((1 - t) * 2.3f));
            }
        }
    }
}
