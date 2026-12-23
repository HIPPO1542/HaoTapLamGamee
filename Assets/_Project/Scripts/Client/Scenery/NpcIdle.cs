using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Hoạt ảnh từng khung. Điểm tựa, kích thước và biển tên cố định trong suốt lượt chơi.</summary>
    [RequireComponent(typeof(SpriteRenderer)), DisallowMultipleComponent]
    public sealed class NpcIdle : MonoBehaviour
    {
        private static readonly int[] Cycle =
        {
            0,0,0,1,2,3,3,4,4,3,2,1,0,0,0,0,1,2,3,4,5,6,7,7,6,5,4,3,2,1,0,0,
            0,0,1,2,3,4,4,3,2,1,0,0,0,1,2,3,5,6,8,9,9,8,6,5,3,2,1,0
        };
        private static readonly int[] Hammer = {0,1,2,4,6,8,9,9,9,6,2,0,0,0,1,2,4,6,8,9,9,6,2,0,0,0,0,0,0,0,0,0};
        private int[] _poses=Cycle;
        private SpriteRenderer _body;
        private Sprite[] _frames;
        private float _phase, _fps;
        // Giữ tham chiếu đến bộ hình đang dùng qua các lần Unity dọn tài nguyên.
        private NpcPoseBook _book;

        // Quy đổi kích thước gốc đúng một lần khi dựng cảnh (các ảnh nguồn có độ phân giải khác nhau).
        internal static void Attach(SpriteRenderer visual, bool smith=false)
        {
            float height = visual.sprite.rect.height / visual.sprite.pixelsPerUnit;
            var idle = visual.gameObject.AddComponent<NpcIdle>();
            if(smith)
            {
                idle._poses=Hammer;
                idle._phase=0;
                idle._fps=12;
            }
            if (idle._frames != null)
                visual.transform.localScale *= height / (NpcPoseBook.Height / 32f);
        }

        private void Awake()
        {
            _body = GetComponent<SpriteRenderer>();
            _book = Resources.Load<NpcPoseBook>("NpcPoses");
            _frames = _book ? _book.Frames(_body.sprite) : null;
            if (_frames == null) { enabled = false; return; }
            float offset = Mathf.Repeat(transform.position.x*0.381966f,1f);
            _phase = offset*Cycle.Length;
            _fps = Mathf.Lerp(6.5f,8f,offset);
            _body.sprite = _frames[0];
        }

        private float _nextPose;

        private void Update()
        {
            if (Time.time < _nextPose) return;
            int frame = (int)(Time.time * _fps + _phase);
            _nextPose = (frame + 1 - _phase) / _fps;
            int pose = _poses[frame % _poses.Length];
            if (_body.sprite != _frames[pose]) _body.sprite = _frames[pose];
        }
    }
}
