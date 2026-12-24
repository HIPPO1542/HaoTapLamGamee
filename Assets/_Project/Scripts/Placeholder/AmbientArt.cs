using UnityEngine;

namespace MaPhap.Placeholder
{
    /// <summary>Hình tạm cho cả map trên một texture chung, 32 px/unit.</summary>
    internal sealed class AmbientArt
    {
        private const int Cell = 16;
        private readonly Texture2D _texture;
        private readonly Sprite[] _frames;
        internal Sprite Leaf => _frames[0];
        internal Sprite Needle => _frames[1];
        internal Sprite Maple => _frames[2];
        internal Sprite Reed => _frames[3];
        internal Sprite Glint => _frames[4];
        internal Sprite Spark => _frames[5];
        internal Sprite Ripple => _frames[6];
        internal Sprite Drop => _frames[7];
        internal Sprite Smoke => _frames[8];
        internal Sprite Glow => _frames[9];

        internal Sprite Butterfly => _frames[10];
        internal Sprite Swallow(bool down) => _frames[down?12:11];

        internal Sprite Torch => _frames[16];
        internal Sprite Fish => _frames[13];
        internal Sprite Bat(bool folded) => _frames[folded ? 15 : 14];

        internal AmbientArt()
        {
            _texture = new Texture2D(Cell*17,Cell,TextureFormat.RGBA32,false)
                { name = "Bụi và lá", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            _texture.SetPixels32(new Color32[_texture.width*_texture.height]);
            _frames = new Sprite[17];
            Draw(0,"    +++#","  +*oo=#"," +*oo=# "," +o==#  "," =###   ","#       ");
            Draw(1,"     *+","   *+  ","  o=   "," *o##+ ","#      ");
            Draw(2,"    *   "," * *o * "," +ooo+# ","*=o*o=+#"," #=o==# ","  #=##  ","  #     ");
            Draw(3,"       +*","    ++oo#","  +oo==# "," oo=##   ","=#       ");
            Draw(4,"   .   ","   +   ","  .o.  ",".+o*o+.","  .o.  ","   +   ","   .   ");
            Draw(5," .. ",".oo.",".*o."," .. ");
            Draw(6,"         .oo. "," .oooo.       ","     .o*ooo.  ");
            Draw(7," . "," o ","+*o","+oo"," + ");
            Draw(8,"     ...    ","    .***.   "," ..****o..  ",".*****ooo+. ",".ooooooo+++."," .+++++++.  ","   ..++.    ");
            Draw(9,"    .....    ","   .+++++.   ","  .+ooooo+.  "," .+oo***oo+. ",".+oo*****oo+."," .+oo***oo+. ","  .+ooooo+.  ","   .+++++.   ","    .....    ");
            Draw(10,"##      ##","#o+#  #+o#","#*o+##+o*#"," #+o##o+# ","  #o##o#  "," #+=##=+# ","  ##  ##  ");
            Draw(11,"#              "," ##        ##  ","  ###    ###   ","   ###  ###    ","    ###### ##  ","   #########++ "," ###   ###     ","#              ");
            Draw(12,"           ##  ","  ##########++ ","##  ######     ","   ###  ###    ","  ##     ##    "," #        ##   ","            #  ");
            Draw(13,"      ==    ","#   =ooo+=  "," =#oooooo#= "," =#++***oo= ","#   ====+   ","      =     ");
            Draw(14,"  ##       ##  "," ##   # #   ## ","###==#####==###","  #####+####   ","   #  ###  #   ","       #       ");
            Draw(15,"      # #      ","    #######    ","   ##=#+#=##   ","   #  ###  #   ","  ##   #   ##  ","  #         #  ");
            Draw(16,"  *  "," *o* "," o*o ","*o*oo"," *** ","#####","#===#"," ### "," #=# "," #=# "," #=# "," ### ");
            _texture.Apply(false,true);
        }

        private void Draw(int index,params string[] rows)
        {
            int width = 0;
            foreach (var row in rows) width = Mathf.Max(width,row.Length);
            int left = index * Cell;
            for (int y=0;y<rows.Length;y++)
            for (int x=0;x<rows[y].Length;x++)
            {
                Color32 c = rows[y][x] switch
                {
                    '#' => new Color32(76,62,61,230), '=' => new Color32(133,126,117,255),
                    '+' => new Color32(202,190,164,245), 'o' => new Color32(254,239,206,255),
                    '*' => new Color32(255,255,255,255), '.' => new Color32(255,255,220,76),
                    _ => new Color32(0,0,0,0)
                };
                _texture.SetPixel(left+x,rows.Length-1-y,c);
            }
            _frames[index] = Sprite.Create(_texture,new Rect(left,0,width,rows.Length),Vector2.one*0.5f,
                32,0,SpriteMeshType.FullRect);
        }

        internal void Dispose()
        {
            foreach (var sprite in _frames) Object.Destroy(sprite);
            Object.Destroy(_texture);
        }
    }
}
