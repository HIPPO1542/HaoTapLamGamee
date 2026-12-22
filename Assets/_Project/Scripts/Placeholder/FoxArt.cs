using UnityEngine;

namespace MaPhap.Placeholder
{
    // Atlas tạm của hồ ly. Gốc hình nằm ở ngực, đuôi xòe về sau khi tiến hóa.
    internal sealed class FoxArt
    {
        private const int W = 80, H = 64;
        private const int Ink = 0x141433, Deep = 0x203660, Blue = 0x14638b, Jade = 0x00acb2,
            Ice = 0x4ff9e0, White = 0xe4fffa, Gold = 0xffb740, Light = 0xfff49d, Red = 0xf33942;
        private readonly Sprite[] _frames = new Sprite[12];
        private readonly Texture2D _atlas;
        private readonly Color32[] _pixels = new Color32[W*H];

        internal FoxArt(int tier)
        {
            _atlas = new Texture2D(W*4, H*3, TextureFormat.RGBA32, false)
            {
                name = $"Hồ ly {tier}", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            for (int i = 0; i < _frames.Length; i++)
            {
                System.Array.Clear(_pixels, 0, _pixels.Length);
                Draw(tier, i);
                Outline();
                _atlas.SetPixels32(i%4*W, i/4*H, W, H, _pixels);
            }
            _atlas.Apply(false, true);
            for (int i = 0; i < _frames.Length; i++)
            {
                _frames[i] = Sprite.Create(_atlas, new Rect(i%4*W, i/4*H, W, H),
                    new Vector2(46f/W, 30f/H), 32, 0, SpriteMeshType.FullRect);
                _frames[i].name = $"HoLy_{tier}_{i}";
            }
        }

        internal Sprite Pose(float time, float sinceHit) => _frames[sinceHit < .24f
            ? 8 + (int)(sinceHit / .06f) : (int)(time * 12) % 8];

        internal void Release()
        {
            foreach (var frame in _frames) Object.Destroy(frame);
            Object.Destroy(_atlas);
        }

        private void Dot(int x, int y, int c)
        {
            if ((uint)x < W && (uint)y < H)
                _pixels[y*W+x] = new Color32((byte)(c>>16), (byte)(c>>8), (byte)c, 255);
        }

        private void Oval(int x, int y, int w, int h, int c)
        {
            for (int j = -h; j <= h; j++)
            for (int i = -w; i <= w; i++)
                if (i*i*h*h + j*j*w*w <= w*w*h*h) Dot(x+i,y+j,c);
        }

        private void Fang(int x, int y, int dx, int dy, int r, int c)
        {
            int n = Mathf.Max(1, Mathf.Abs(dx)+Mathf.Abs(dy));
            for (int i = 0; i <= n; i++)
            {
                int s = r*(n-i)/n;
                Oval(x+i*dx/n, y+i*dy/n, s, s, c);
            }
        }

        private void Outline()
        {
            bool Solid(int p) => _pixels[p].a == 255;
            for (int p = W; p < _pixels.Length-W; p++)
                if (!Solid(p) && (Solid(p-1) || Solid(p+1) || Solid(p-W) || Solid(p+W)))
                    _pixels[p] = new Color32(13, 16, 44, 254);
        }

        private void Draw(int tier, int frame)
        {
            bool bite = frame >= 8;
            int reach = frame switch { 8 => 5, 9 => 7, 10 => 4, 11 => 2, _ => 0 };
            float phase = frame * Mathf.PI / 4;
            int bob = Mathf.RoundToInt(Mathf.Sin(phase));
            int y = 30 + bob;
            int accent = tier == 3 ? Gold : Ice;

            // Đuôi lửa cuộn lệch pha, duỗi khi lao tới.
            for (int k = 1-tier; k <= tier-1; k++)
            for (int i = 0; i <= 28; i++)
            {
                float t = i/28f;
                int u = 39 - i - tier + k*k;
                int v = y + Mathf.RoundToInt((k*10 + (bite ? 0 : 5))*t +
                    4*Mathf.Sin(phase - t*5 + k*.6f)*t + 2*Mathf.Sin(t*6));
                int r = Mathf.RoundToInt((1-t)*2 + Mathf.Sin(t*Mathf.PI)*3);
                int c = i > 22 ? White : i > 17 ? Ice : k%2 == 0 ? Jade : Blue;
                for (int j = -r; j <= r; j++)
                    Dot(u,v+j, j == -r && r > 0 ? Deep : j > r/2 ? Ice : c);
                if (i == 19) Fang(u,v+1,-7,5,1,accent);
            }

            // Chân sau, ngực và móng vuốt.
            Fang(37,y-3,-11,-6,4,Deep);
            Fang(36,y,-8,-9+bob,4,Blue);
            Fang(31,y-6,-6,-4+bob,2,Ice);
            Fang(48,y-3,6+reach,-9,4,Deep);
            Oval(42,y,12+reach,7,Deep);
            Oval(42,y+2,12+reach,5,Jade);
            Fang(41,y+5,-10,2,2,Ice);
            int x = 52 + reach;
            int paw = x + (bite ? 10 : 0);
            int low = y - (bite ? 5 : 11) + bob;
            Fang(x-5,y-2,paw-x+5,low-y+1,5,Blue);
            Oval(paw,low,4,2,Jade);
            for (int i = 0; i < 3; i++) Fang(paw+i*2,low,1,-3,1,White);

            // Bờm nhiều lớp và giáp vai.
            for (int j = 0; j < 3+tier; j++)
            {
                int h = y + 9 - j*3;
                int dx = -8-tier*2+j%2*3;
                Fang(x-4,h,dx,6-j*2,5,Deep);
                Fang(x-4,h+1,dx+1,6-j*2,3,j%2 == 0 ? Ice : Jade);
            }
            if (tier >= 2)
            {
                Oval(x-6,y,6,6,Ink);
                Fang(x-5,y+2,-9,4,4,accent);
                Fang(x-6,y+1,-7,3,3,Deep);
                Fang(x-6,y,-1,-6,3,accent);
                Oval(x-6,y,2,2,Ink);
                Oval(x-6,y,1,1,Red);
            }

            int b = y + 5 - reach/2;
            Fang(x+5,b+5,-2,10,4,Blue);
            Oval(x+3,b,8,7,Jade);
            Fang(x,b+4,-9,11,5,Ice);
            Fang(x,b+3,-7,9,3,Deep);
            Fang(x+4,b-3,-7,-6,4,White);
            Fang(x+2,b-1,-8,0,3,Ice);
            int jaw = bite ? 5 : 2;
            Fang(x+6,b-5,7,-jaw,3,Ice);
            Fang(x+6,b-4,7,1-jaw,2,Ink);
            if (bite) Fang(x+7,b-5,4,-3,1,Red);
            Fang(x+8,b-2,6,1,3,White);
            Fang(x+11,b-3,0,-jaw,1,White);
            Oval(x+13,b-1,2,1,Ink);
            Fang(x+7,b+1,-7,3,3,Ink);
            Fang(x+6,b+1,-5,2,1,Red);
            Dot(x+6,b+1,Light);
            if (tier >= 2)
            {
                Fang(x+7,b+4,-8,9,3,Deep);
                Fang(x+7,b+5,-8,9,2,accent);
                Fang(x+7,b+5,2,5,1,Light);
            }
            if (tier == 3)
            {
                Fang(x+6,b+6,-2,11,2,Gold);
                Fang(x+6,b+7,-2,10,1,Light);
                Oval(x+6,b+5,1,2,Red);
                Fang(x-4,y+6,-12,12,2,Gold);
            }
        }
    }
}
