using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Chỉ thay đổi hình NPC. Chân, bảng tên và vùng tương tác được giữ nguyên.</summary>
    [RequireComponent(typeof(SpriteRenderer)), DisallowMultipleComponent]
    public sealed class NpcIdle : MonoBehaviour
    {
        private Vector3 _basePosition, _baseScale;
        private float _pivotHeight, _phase, _tempo;

        private void Awake()
        {
            _basePosition = transform.localPosition;
            _baseScale = transform.localScale;
            _pivotHeight = -GetComponent<SpriteRenderer>().sprite.bounds.min.y * _baseScale.y;
            float offset = Mathf.Repeat(_basePosition.x * 0.381966f,1f);
            _phase = offset * Mathf.PI * 2f;
            _tempo = Mathf.Lerp(1.78f,2.46f,offset);
        }

        private void LateUpdate()
        {
            float beat = Time.time * _tempo + _phase;
            // Một nhịp thở dài, thỉnh thoảng nhún nhẹ rồi trở lại tư thế đứng.
            float dip = Mathf.Max(0f,Mathf.Cos(beat * 0.36f + _phase) * 5f - 4f);
            float stretch = 0.017f * Mathf.Sin(beat) - 0.033f * dip * dip;
            transform.localScale = new Vector3(_baseScale.x*(1f-0.26f*stretch),
                _baseScale.y*(1f+stretch),_baseScale.z);
            transform.localPosition = _basePosition + Vector3.up * (_pivotHeight * stretch);
        }

        private void OnDisable()
        {
            transform.localPosition = _basePosition;
            transform.localScale = _baseScale;
        }
    }
}
