using UnityEngine;

namespace MaPhap.Placeholder
{
    // Chung dáng và màu lông với hồ ly nhỏ. Mỗi mốc thêm một đôi đuôi.
    internal sealed class FoxArt
    {
        private const int W = 80, H = 64;
        private const int Ink = 0x0b436a, Shade = 0x106080, Deep = 0x0b9693,
            Teal = 0x07d9b9, Mint = 0x51e7d4, Ice = 0x90f1ea, Snow = 0xcdfcfd,
            White = 0xf4ffff, Honey = 0xffb954, Gold = 0xffec98;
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
                _atlas.SetPixels32(i%4*W, i/4*H, W, H, _pixels);
            }
            _atlas.Apply(false, true);
            for (int i = 0; i < _frames.Length; i++)
            {
                _frames[i] = Sprite.Create(_atlas, new Rect(i%4*W, i/4*H, W, H),
                    new Vector2(38f/W, 32f/H), 32, 0, SpriteMeshType.FullRect);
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

        // Điểm ảnh tính từ góc trên trái. Chừa chỗ bên phải cho cú vồ.
        private void Dot(int x, int y, int color)
        {
            if ((uint)x < W && (uint)y < H)
                _pixels[(H-1-y)*W+x] = new Color32((byte)(color>>16), (byte)(color>>8), (byte)color, 255);
        }

        private void Stamp(int x, int y, string[] rows)
        {
            for (int j = 0; j < rows.Length; j++)
            for (int i = 0; i < rows[j].Length; i++)
            {
                int color = rows[j][i] switch
                {
                    '#' => Ink, 's' => Shade, 'd' => Deep, 't' => Teal, 'm' => Mint,
                    'i' => Ice, 'w' => Snow, '*' => White, 'g' => Gold, 'h' => Honey, _ => 0
                };
                if (color != 0) Dot(x+i, y+j, color);
            }
        }

        // Tách tai, má và mõm để khi cắn không kéo giãn cả mặt.
        private static readonly string[] Head =
        {
            "   ##",
            "   #im##       ##",
            "   #witt#     #mt#",
            "   #siwmt#    #tt#",
            "   #dswwmt#  #dmt#",
            "   #tdiwwtt# #dwt#",
            "   #tdiw*itt#dmit#",
            "   #tdiw*witddtms#",
            "   #ttdiwwwmtdd##",
            "    #tdiwwwitttmm#",
            "    #ttmwwwmtttiim#",
            "    #tttmimttttmimt#",
            "     #tttmttttttmmt#",
            "#####dtttttttttttmt#",
            " #mttttttmttttt##ttd#",
            "  #dttttttmttt#*##tm#",
            "   ##dtttttmit#s##tim#",
            "     #dtttmiiimddmiwwi#",
            "    #diimiiwwwwwwwwwws#",
            "     ##iwwww******wii#",
            "       ##siwwwwwiis##",
            "         #########"
        };

        private static readonly string[] Body =
        {
            "     ######   ####",
            "   ##mttttt##diwwi#",
            "  #mittmtttttiw**wi#",
            " #miimtttttttiw**ww#",
            " #timtttttttdiw*wwi#",
            " #tmttttttdtdmiwwis#",
            " #tttttttmiddtmwis#",
            " #dttttdiiwdttdis#",
            "  #dtttd##sdttd##",
            "   #ttd#  #ttd#",
            "   #mi#   #mi#",
            "    #s#    ##",
            "     #"
        };

        private static readonly string[] Paw = { " #dd#", "#tti#", "#mi#", " #s#", "  #" };
        private static readonly string[] HindLeg = { " ####", "#mittmtt", "#diwwii#", " ######" };
        private static readonly string[] Foreleg =
        {
            "   ttd#",
            "  dttd#",
            "  #ttmi####",
            "  #dttmiwww#",
            "   #diiiww#",
            "    ######"
        };
        private static readonly string[] Muzzle = { "wwww##", "**ww##", "iiis#", "###" };
        private static readonly string[] Bite = { "www###", "**ww##", "#w###", "#h#", "wi#", "##" };
        private static readonly string[] Charm = { " # ", "#g#", "#h#", " # " };

        private void Draw(int tier, int frame)
        {
            float phase = frame * Mathf.PI / 4;
            int reach = frame switch { 8 => 2, 9 => 6, 10 => 5, 11 => 2, _ => 0 };
            int bob = Mathf.RoundToInt(Mathf.Sin(phase));
            int x = 34 + reach;
            int y = 34 + bob - reach/3;
            // Lớp xa đậm hơn. Mỗi đuôi có một nhịp riêng và giữ gốc ở hông.
            if (tier == 3)
            {
                Tail(x,y,-2,phase,reach);
                Tail(x,y,2,phase,reach);
            }
            if (tier >= 2)
            {
                Tail(x,y,-1,phase,reach);
                Tail(x,y,1,phase,reach);
            }
            Tail(x,y,0,phase,reach);

            if (reach == 0)
            {
                Stamp(x+5,y+6-bob,Paw);
                Stamp(x+13,y+6+bob,Paw);
            }
            Stamp(x,y,Body);
            // Lông hông nối liền gốc đuôi.
            Dot(x+1,y+3,Mint);
            Dot(x+1,y+4,Teal);
            Dot(x+1,y+5,Deep);
            if (reach > 0)
            {
                Stamp(x-5,y+7,HindLeg);
                Stamp(x+9,y+7,Foreleg);
            }
            int hx = x+1+reach/2;
            int hy = y-19+reach/2;
            Stamp(hx,hy,Head);
            Stamp(hx+20,hy+17,reach >= 5 ? Bite : Muzzle);
            if (tier >= 2)
            {
                Stamp(x+13,y+6,Charm);
                Dot(hx+16,hy+10,Gold);
                Dot(hx+16,hy+11,Honey);
            }
            if (tier == 3)
            {
                // Viền tai và ấn ngôi sao chỉ xuất hiện khi đủ năm đuôi.
                Dot(hx+5,hy+8,Honey);
                Dot(hx+6,hy+8,Gold);
                Dot(hx+6,hy+9,Honey);
                Dot(hx+7,hy+9,Gold);
                Dot(hx+15,hy+11,Gold);
                Dot(hx+17,hy+11,Gold);
                Dot(hx+16,hy+12,Gold);
                Dot(hx+16,hy+11,White);
                Dot(x+11,y+4,Honey);
                Dot(x+12,y+5,Gold);
                Dot(x+16,y+5,Gold);
                Dot(x+17,y+4,Honey);
            }
        }

        private void Tail(int x, int y, int index, float phase, int reach)
        {
            // Hai cung nối nhau ở phần lông dày nhất, chóp đuôi uốn ngược.
            (Vector2 bend, Vector2 middle, Vector2 curl, Vector2 tip) = index switch
            {
                -2 => (new Vector2(0,-4), new Vector2(-6,-16), new Vector2(-11,-27), new Vector2(-19,-28)),
                -1 => (new Vector2(-4,-1), new Vector2(-12,-12), new Vector2(-22,-24), new Vector2(-26,-13)),
                 1 => (new Vector2(-5,5), new Vector2(-15,10), new Vector2(-26,16), new Vector2(-29,7)),
                 2 => (new Vector2(-1,11), new Vector2(-9,17), new Vector2(-16,23), new Vector2(-22,18)),
                 _ => (new Vector2(-7,9), new Vector2(-15,-2), new Vector2(-25,-15), new Vector2(-30,0))
            };
            Vector2 root = new Vector2(4,4);
            int layer = Mathf.Abs(index);
            float wave = phase + index*1.15f;
            middle.y += Mathf.Sin(wave)*2;
            curl.y += Mathf.Sin(wave-.6f)*3;
            tip.y += Mathf.Sin(wave-1.3f)*3;
            tip.x -= reach*.6f;
            float fold = 1-reach*.035f;
            // Tô chồng các lát tròn, giữ đường viền 1 px quanh từng đuôi.
            for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i <= 56; i++)
            {
                float t = i/56f;
                float a = i < 28 ? t*2 : t*2-1, b = 1-a;
                Vector2 p = i < 28
                    ? root*(b*b) + bend*(2*b*a) + middle*(a*a)
                    : middle*(b*b) + curl*(2*b*a) + tip*(a*a);
                int cx = x + Mathf.RoundToInt(p.x);
                int cy = y + Mathf.RoundToInt(4+(p.y-4)*fold);
                float width = 4.9f-layer*.54f;
                float slope = t/.55f;
                float radius = t < .55f ? 1.5f + (width-1.5f)*slope*slope : width*(1-t)/.45f;
                int size = Mathf.CeilToInt(radius+1);
                float r = radius + 1-pass;
                for (int j = -size; j <= size; j++)
                for (int k = -size; k <= size; k++)
                {
                    if (k*k+j*j > r*r) continue;
                    int c = Ink;
                    if (pass == 1)
                    {
                        c = layer == 2 ? Deep : Teal;
                        if (j > radius*.45f) c = layer == 2 ? Shade : Deep;
                        if (j < -radius*.25f) c = layer == 2 ? Teal : Mint;
                        if (t > .42f && j < -radius*.62f) c = Ice;
                        if (t > .58f && k < -1 && j < 0) c = Snow;
                        if (t > .62f + j*.025f) c = j < 0 ? Ice : Mint;
                        if (t > .71f + j*.018f) c = j < 0 ? Snow : Ice;
                        if (t > .86f) c = White;
                    }
                    Dot(cx+k,cy+j,c);
                }
            }
        }
    }
}
