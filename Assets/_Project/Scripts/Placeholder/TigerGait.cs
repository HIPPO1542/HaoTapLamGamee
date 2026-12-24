using UnityEngine;
using V = UnityEngine.Vector2;

namespace MaPhap.Placeholder
{
    // Một chu kỳ đi bốn nhịp và một chu kỳ chạy nhanh, dùng chung thân của từng bậc.
    internal sealed class TigerGait
    {
        private const int Steps = 24, Width = 80, Height = 56, Rest = Steps * 2;
        private readonly Sprite[] _sprites = new Sprite[Rest + 2];
        private readonly Texture2D _atlas;
        private readonly int _hip, _chest, _leg;
        private readonly float _size;
        private float _phase;
        private bool _running;

        internal TigerGait(int stage)
        {
            Sprite body = BeastArt.Frames(1, stage)[1];
            var rect = body.rect;
            int w = (int)rect.width, h = (int)rect.height;
            var pixels = body.texture.GetPixels((int)rect.x, (int)rect.y, w, h);
            (_hip, _chest, _leg) = stage switch
            {
                0 => (-9, 6, 10), 1 => (-10, 7, 11), 2 => (-11, 8, 12), _ => (-12, 9, 15)
            };
            _size = _leg / 13f;
            var sheet = new PixelCanvas(Width * 10, Height * 5);
            for (int i = 0; i < _sprites.Length; i++)
            {
                var c = new PixelCanvas(Width, Height);
                bool run = i >= Steps && i < Rest;
                float phase = i % Steps / (float)Steps;
                float pulse = Mathf.Sin((phase - .15f) * Mathf.PI * (run ? 2 : 4));
                int bob = i == Rest ? 0 : i > Rest ? -2 : Mathf.RoundToInt(pulse * (run ? -2 : -1));
                Leg(c, false, true, phase, bob, run, i);
                Leg(c, true, true, phase, bob, run, i);
                // Chỉ giữ phần thân phía trên bụng.
                int offset = Width / 2 - Mathf.RoundToInt(body.pivot.x);
                for (int y = _leg; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color32 p = pixels[y*w + x];
                    if (p.a < 60 || (x + offset < Width/2 + _hip - 5 && y < _leg + 3)) continue;
                    if (y == _leg) p = Color32.Lerp(p, Ink(0x17152d), .68f);
                    c.Set(offset + x, y + bob, p);
                }
                Leg(c, false, false, phase, bob, run, i);
                Leg(c, true, false, phase, bob, run, i);
                // Lông ở vai và hông phủ lên đầu khớp để không có viền cắt ngang.
                for (int y = _leg + 1; y < _leg + 6; y++)
                for (int x = 0; x < w; x++)
                {
                    Color32 hair = pixels[y*w+x];
                    if (hair.a < 190 || (x + offset < Width/2 + _hip - 5 && y < _leg + 3)) continue;
                    int u = offset + x, v = y + bob;
                    c.Set(u,v,Color32.Lerp(c.Get(u,v),hair,(y - _leg) / 3f));
                }
                for (int row = 0; row < Height; row++)
                    System.Array.Copy(c.Pixels, row * Width, sheet.Pixels,
                        (i / 10 * Height + row) * sheet.Width + i % 10 * Width, Width);
            }
            _atlas = sheet.ToTexture();
            _atlas.Apply(false,true);
            for (int i = 0; i < _sprites.Length; i++)
            {
                var tile = new Rect(i % 10 * Width, i / 10 * Height, Width, Height);
                _sprites[i] = Sprite.Create(_atlas,tile,new V(.5f,body.pivot.y / Height),
                    body.pixelsPerUnit,0,SpriteMeshType.FullRect);
                _sprites[i].name = $"Tiger_{stage}_{i}";
            }
        }

        private float Stride(bool run) => (run ? 68f : 31f) * _size;

        internal Sprite Step(float pixels, float dt, bool pounce)
        {
            if (pounce) return _sprites[Rest+1];
            if (pixels < .01f || dt <= 0) return _sprites[Rest];
            _running = pixels > (_running ? 110f : 136f) * _size * dt;
            _phase = Mathf.Repeat(_phase + pixels / Stride(_running), 1);
            return _sprites[(_running ? Steps : 0) + (int)(_phase * Steps)];
        }

        private void Leg(PixelCanvas c, bool front, bool far, float phase, int bob, bool run, int index)
        {
            // Lúc đi, chân sau đặt trước chân trước cùng bên. Chạy nhanh thì hai chân sau đẩy cùng nhịp.
            float delay = run ? (front ? .42f : 0) + (far ? .1f : 0)
                              : (front ? .19f : 0) + (far ? .5f : 0);
            float t = Mathf.Repeat(phase - delay, 1);
            float contact = run ? .32f : .62f;
            float swing = Mathf.Clamp01((t - contact) / (1 - contact));
            float lift = Mathf.Sin(swing * Mathf.PI);
            // Khi tì chân, độ lùi của bàn chân bằng đúng quãng đường thân đi tới.
            float travel = t <= contact ? contact * .5f - t :
                contact * (Mathf.SmoothStep(0, 1, swing) - .5f);
            float offset = travel * Stride(run);
            if (index >= Rest)
            {
                offset = (far ? -2 : 3) * (front ? 1 : -1);
                if (index > Rest && front) offset += 5;
                lift = 0;
            }
            float start = Width / 2 + (front ? _chest : _hip);
            V root = new(start, _leg + bob + 1);
            V paw = new(start + offset, 2 + lift * (run ? 6 : 4) * _size);
            V joint = V.Lerp(root, paw, .42f) + V.right * ((front ? -1 : 1) * (2 + lift) * _size);
            V ankle = V.Lerp(joint, paw, .58f) + V.left * (front ? .6f : 2.8f * _size);
            var rim = Ink(0x211e37);
            var shade = Ink(far ? 0x49446a : 0x8380a4);
            var fur = Ink(far ? 0x8c88a9 : 0xdadcf6);
            var light = Ink(far ? 0x9b99b4 : 0xfffbff);
            float r = 1.55f + .65f * _size;
            for (int pass = 0; pass < 2; pass++)
            {
                float border = 1 - pass;
                Color32 color = pass == 0 ? rim : shade;
                Stroke(c, root, joint, r + border + (front ? 0 : .8f), color);
                Stroke(c, joint, ankle, r + border, color);
                Stroke(c, ankle, paw, r + border - .35f, color);
                Stroke(c, paw, paw + V.right * (2 + _size), 1.48f + border, color);
            }
            Stroke(c, root, joint + V.right, r - .4f, fur);
            Stroke(c, joint + V.right, ankle + V.right, r - .9f, fur);
            Stroke(c, ankle + V.right, paw, 1.05f, fur);
            Stroke(c, paw, paw + V.right * 2.5f, 1.25f, light);
            Stroke(c, ankle + V.up, paw, .8f, light);
            Stroke(c, root + new V(-2,-1), root + new V(1,-2), .85f, rim);
            Stroke(c, joint + V.left * 2, joint, .7f, rim);
            c.Set(Mathf.RoundToInt(paw.x)+2,Mathf.RoundToInt(paw.y)-1,shade);
        }

        private static void Stroke(PixelCanvas c, V a, V b, float radius, Color32 ink)
        {
            int n = Mathf.Max(1,Mathf.CeilToInt(V.Distance(a,b)*1.5f));
            for (int i=0; i<=n; i++)
            {
                V p = V.Lerp(a,b,(float)i/n);
                c.FillEllipse(p.x+.5f,p.y+.5f,radius,radius,ink);
            }
        }

        private static Color32 Ink(int rgb) => new((byte)(rgb >> 16),(byte)(rgb >> 8),(byte)rgb,255);

        internal void Dispose()
        {
            foreach (var sprite in _sprites) Object.Destroy(sprite);
            Object.Destroy(_atlas);
        }
    }
}
