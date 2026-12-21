using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Placeholder
{
    /// <summary>Đạo cụ pixel tạm, chia sẻ theo từng lần vào làng.</summary>
    public sealed class OriginArt : MonoBehaviour
    {
        public Sprite Banner { get; private set; }
        public Sprite Relic { get; private set; }
        public Sprite Cart { get; private set; }
        public Sprite Boat { get; private set; }
        public Sprite Desk { get; private set; }

        public void PaintStation()
        {
            var jade = new Color32(42,165,163,255);
            Boat = Draw(jade, new[] {
                "             #oo#            ",
                "            ##==###          ",
                "         ##oo#****=##        ",
                "       ##ooo+#******=##      ",
                "      #oooo++#*******==#     ",
                "     #oooo+++#**ooo****#     ",
                "     #ooo++++#**o=o****#     ",
                "    #oooo+++=#********=#     ",
                "    #ooo++++=#*******=#      ",
                "    ####++++=#======##       ",
                "        ######               ",
                "  ##         #          #### ",
                "  #=##       #        ##==#  ",
                "   #==###############====#   ",
                "    #**o====o====o****o*#    ",
                "     #++++++++++++++++##     ",
                "       ###############       "});
            Desk = Draw(jade,new[] {
                "  ######    ###  ", "  #oooo#    #o#  ", "#################",
                "#===============#", "#################", " #*#         #*# ", " #+#         #+# ", " ###         ### "});
        }

        public void Paint(ElementType type, Color tone)
        {
            Banner = Draw(tone, new[] {
                "###+++++++###", " o#=======#o ", "  #*******#  ", "  #***o***#  ",
                "  #**ooo**#  ", "  #*oo=oo*#  ", "  #**ooo**#  ", "  #***o***#  ",
                "  #*******#  ", "  #=======#  ", "  #**###**#  ", "  #*#   #*#  ", "  ##     ##  " });
            string[] shape = type switch
            {
                ElementType.Kim => new[] {"    ###    ","   #=o=#   ","  #=====#  ","  #ooo==#  ","  #=o===#  "," #==o====# ","#ooooooooo#"," ######### ","    #=#    "},
                ElementType.Moc => new[] {"      #### ","    ##oo*# "," ## #o**#  ","#oo##**#   "," #**#+#    ","  ##+#     ","    #+#### ","  ###+*oo# "," #**##**#  "},
                ElementType.Thuy => new[] {"    ##    ","   #o*#   ","  #oo**#  "," #oo****# ","#oo******#","#o*******#","#***ooo**#"," #******# ","  ######  "},
                ElementType.Hoa => new[] {"    ##    ","    #*#   "," #  #**#  ","#*##***# #","#****=**##","#***=o==*#","#**=ooo=*#"," #*=oo=*# ","  ######  "},
                _ => new[] {"    ####   ","  ##oo==#  "," #oo====#  "," #==***=## ","#==*****==#","#=*******=#","#******+++#"," ######### "}
            };
            Relic = Draw(tone, shape);
            Cart = Draw(tone, new[] {"  ###  ###      "," #===##o==#     ","#****#====##    ","#++++++++++#    ","#==========#####","############    ","  #o#  #o#      ","  ###  ###      "});
        }

        public Sprite SurveyPost(Color color)
        {
            Relic = Draw(color, new[] {
                "    ###    ", "  ##*o*##  ", " ##*****## ", " #==ooo==# ", " ######### ",
                "   #o=+#   ", "   #o=+#   ", "   #**+#   ", "   #o=+#   ", "  ##==+##  ", "  #######  " });
            return Relic;
        }

        public Sprite BrokenPipe()
        {
            Relic = Draw(Color.cyan, new[] {
                "  ###       ###  ", " ##o########o=## ", " #=o=oooo#==o==# ",
                " #===####=+====# ", " #+++#  #++++++# ", "  ###    ######  " });
            return Relic;
        }

        private static Sprite Draw(Color tone, string[] rows)
        {
            int w = rows[0].Length, h = rows.Length;
            var tex = new Texture2D(w*4, h*4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < h*4; ++y)
            for (int x = 0; x < w*4; ++x)
            {
                string row = rows[h-1-y/4];
                char c = x/4 < row.Length ? row[x/4] : ' ';
                tex.SetPixel(x, y, c switch { '#' => new Color32(46,31,38,255), '=' => new Color32(229,153,57,255),
                    'o' => new Color32(255,239,155,255), '+' => new Color32(134,78,42,255), '*' => tone, _ => Color.clear });
            }
            tex.Apply(false,true);
            return Sprite.Create(tex, new Rect(0,0,w*4,h*4), new Vector2(0.5f,0.5f), 32);
        }

        private void OnDestroy()
        {
            foreach (Sprite s in new[]{Banner, Relic, Cart, Boat, Desk})
                if (s != null) { Destroy(s.texture); Destroy(s); }
        }
    }
}
