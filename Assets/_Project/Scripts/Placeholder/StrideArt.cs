#if UNITY_EDITOR
using UnityEngine;
using MaPhap.Player;
using V = UnityEngine.Vector2;

namespace MaPhap.Placeholder
{
    // M1 Ngọc Vân. Khớp tính theo pixel từ góc trái trên. Đế giày ở hàng 87.
    public static class StrideArt
    {
        private const int Ink=0x17132a, Hair=0x24223e, Navy=0x343351, Blue=0x515578;
        private const int Jade=0x198884, Bright=0x62e4bd, Deep=0x114459, Gold=0xffbe50;
        private const int Skin=0xdf925f, Blush=0xa45239, Cream=0xfff1ce, Red=0xe63838;

        // Tóc búi lệch, trâm ngọc hình lá, mắt hổ phách. Mốc giữa cổ (11,20).
        private static readonly string[] Head =
        {
            "  ####    ######       ",
            " #nhhh####nnnnnh##     ",
            "#nbbnhhhnnbbbnnnnh##   ",
            "#hhnnhnnbbnnhnnnnnhh#  ",
            " #hh#hnnnnhhnnbbnnnh#  ",
            "  ##j#nhhhnnnhhnnnhhh# ",
            "   #tghhnnhhnnnhhnhhh# ",
            "  #h#hhhnnhhhnnnhhhnnh#",
            " #hhhnnhhhhhnnhhhn#hhh#",
            " #hhnnhhnh#hhnh#hhso#h#",
            " #hhhhhnh#s#hh#s#hsos# ",
            " #hhh##hh#so##sss##ss# ",
            " #hh#os#h#s####sss###  ",
            "  #h#psh#ssww##pssw##  ",
            "  #h#oo#sssw#a#ppswa#  ",
            "   #h##ossspgagppspp#  ",
            "   #hh#ossspppppppps#  ",
            "    ##h#osssspprppso#  ",
            "      ##oosssssssso#   ",
            "        ###ooosoo##    ",
            "          #ooos#       "
        };

        private static Color32 ColorOf(int rgb) =>
            new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        private static void Face(PixelCanvas c,V neck,bool blink)
        {
            int x0=Mathf.RoundToInt(neck.x)-11, y0=Mathf.RoundToInt(neck.y)-20;
            for(int y=0;y<Head.Length;y++)
            for(int x=0;x<Head[y].Length;x++)
            {
                char key=Head[y][x];
                if(key==' ') continue;
                int rgb=key switch
                {
                    'h'=>Hair, 'n'=>Navy, 'b'=>Blue, 's'=>Skin, 'o'=>Blush, 'p'=>0xffbb78,
                    'j'=>Bright, 't'=>Jade, 'g'=>Gold, 'a'=>0x95451e, 'w'=>0xffffff,
                    'r'=>0x893836, _=>Ink
                };
                if(blink && y>=12 && y<=15 && (x>=11 && x<=14 || x>=18 && x<=19))
                    rgb=y==13 ? Ink : Skin;
                c.Set(x0+x,95-y0-y,ColorOf(rgb));
            }
        }

        private static void Stroke(PixelCanvas c,V a,V b,float r,int rgb)
        {
            int n=Mathf.Max(1,Mathf.CeilToInt(V.Distance(a,b)*2));
            for(int i=0;i<=n;i++)
            {
                var p=V.Lerp(a,b,(float)i/n);
                c.FillEllipse(p.x+0.5f,95.5f-p.y,r,r,ColorOf(rgb));
            }
        }

        private static void Leg(PixelCanvas c,V hip,V knee,V ankle,V toe,bool near)
        {
            Stroke(c,hip,knee,4.15f,Ink);
            Stroke(c,knee,ankle,3.25f,Ink);
            Stroke(c,hip,knee,3.35f,near ? Navy : Hair);
            Stroke(c,knee,ankle,2.45f,near ? Navy : Hair);
            Stroke(c,hip-V.up,knee-V.up,1.55f,near ? Blue : Navy);
            Stroke(c,knee+new V(-2,1),knee+V.right,0.9f,Hair);
            V cuff=V.Lerp(knee,ankle,0.73f);
            Stroke(c,cuff,ankle,2.65f,Ink);
            Stroke(c,cuff,cuff,2.1f,near ? Gold : 0xb36235);
            Stroke(c,ankle,toe,2.5f,Ink);
            Stroke(c,ankle,toe,1.65f,near ? Deep : Hair);
            Stroke(c,ankle-V.up,ankle+new V(1,-1),0.9f,near ? Bright : Jade);
        }

        private static void Arm(PixelCanvas c,V shoulder,V elbow,V fist,bool near)
        {
            Stroke(c,shoulder,elbow,3.2f,Ink);
            Stroke(c,elbow,fist,2.6f,Ink);
            Stroke(c,shoulder,elbow,2.4f,near ? 0xd59469 : 0x93645a);
            Stroke(c,shoulder-V.up,V.Lerp(shoulder,elbow,0.78f)-V.up,1.55f,near ? Cream : 0xd7a885);
            Stroke(c,elbow,fist,1.95f,Deep);
            Stroke(c,V.Lerp(elbow,fist,0.25f),V.Lerp(elbow,fist,0.65f),1.4f,near ? Bright : Jade);
            Stroke(c,fist,fist+V.right,3.05f,Ink);
            Stroke(c,fist,fist+V.right,2.05f,near ? Skin : Blush);
            Stroke(c,fist-V.up,fist+new V(1,-1),0.8f,near ? 0xffbb78 : Skin);
        }

        private static void Coat(PixelCanvas c,V waist,V neck,float phase,int tail)
        {
            // Hai dải lụa đi sau hông. Mỗi dải có độ dài và pha riêng.
            for(int k=0;k<2;k++)
            {
                V root=waist+V.left*4, last=root;
                int length=tail-4*k;
                for(int n=1;n<=length;n++)
                {
                    float t=(float)n/length;
                    V tip=root+new V(-n,t*(Mathf.Sin(phase-t*4+k)*2.5f+k*5+(tail<13?8:-2)));
                    Stroke(c,last,tip,k==0?1.65f:1.1f,0x731c35);
                    Stroke(c,last,tip-V.up,0.8f,k==0?0xff5441:Red);
                    last=tip;
                }
            }
            V chest=neck+V.up*2;
            Stroke(c,chest,waist-V.up*2,5.85f,Ink);
            Stroke(c,chest,waist-V.up*2,4.9f,Deep);
            Stroke(c,chest+V.right,waist+new V(1,-2),3.4f,Jade);
            Stroke(c,chest+new V(4,-1),waist+new V(-2,-2),1.3f,Gold);
            Stroke(c,chest+new V(3,-1),waist+new V(-3,-2),0.8f,Cream);
            Stroke(c,waist+V.left*5,waist+V.right*5,1.95f,0x741932);
            Stroke(c,waist+V.left*5-V.up,waist+V.right*5-V.up,1,Red);
            V buckle=waist+V.right*3;
            Stroke(c,buckle,buckle,2,Gold);
            Stroke(c,buckle,buckle,1,Jade);
        }

        // Tiếp đất, đạp mũi chân, thu gót và nâng gối. Hai chân lệch nửa chu kỳ.
        private static readonly int[] Hip = {69,70,71,71,70,69,68,68};
        private static readonly V[] Knee = {
            new(54,75),new(53,77),new(51,78),new(48,78),
            new(44,78),new(41,77),new(40,76),new(40,75),
            new(41,75),new(43,76),new(46,77),new(50,76),
            new(53,74),new(54,73),new(55,72),new(55,73) };
        private static readonly V[] Ankle = {
            new(55,83),new(49,83),new(44,83),new(38,83),
            new(33,82),new(32,79),new(31,76),new(31,73),
            new(33,71),new(35,71),new(38,73),new(41,76),
            new(45,78),new(49,80),new(53,80),new(56,81) };
        private static readonly V[] Toe = {
            new(5,2),new(5,2),new(5,2),new(5,2),
            new(4,3),new(3,4),new(2,5),new(1,5),
            new(0,5),new(0,5),new(1,5),new(2,5),
            new(3,4),new(4,3),new(5,2),new(5,1) };

        private static void Swing(float angle,V shoulder,out V elbow,out V fist)
        {
            float arm=(43*Mathf.Cos(angle)-10)*Mathf.Deg2Rad;
            float fore=(51*Mathf.Cos(angle-0.3f)-9)*Mathf.Deg2Rad;
            elbow=shoulder+new V(Mathf.Sin(arm),Mathf.Cos(arm))*7;
            fist=elbow+new V(Mathf.Cos(fore),-Mathf.Sin(fore))*7;
        }

        public static PixelCanvas Pose(PlayerAnim state,int i,int count)
        {
            var c=new PixelCanvas(96,96);
            float phase=2*Mathf.PI*i/count;
            int bob=Mathf.RoundToInt(Mathf.Sin(phase));
            int tail=11;
            V hip=new V(47,69), lean=new V(1,-9);
            V knee=new V(42,77), ankle=new V(39,83), toe=new V(4,2);
            V backKnee=new V(54,76), backAnkle=new V(56,83), backToe=toe;
            // Tay tính từ hông, chân tính từ gốc khung.
            V elbow=new V(-6,0), fist=new V(1,-2);
            V farElbow=new V(9,-1), farFist=new V(13,-7);
            float hit=Mathf.SmoothStep(0,1,Mathf.Min(i/3f,(count-1-i)/4f));
            bool blink=false;
            switch(state)
            {
                case PlayerAnim.Idle:
                    hip.y+=bob;
                    fist.y+=Mathf.RoundToInt(Mathf.Cos(phase));
                    blink=i==9;
                    break;
                case PlayerAnim.Run:
                    int j=(i+8)%16;
                    hip=new V(46,Hip[i%8]);
                    lean=new V(3,-9);
                    knee=Knee[i]; ankle=Ankle[i]; toe=Toe[i];
                    backKnee=Knee[j]; backAnkle=Ankle[j]; backToe=Toe[j];
                    Swing(phase+0.22f,lean+new V(4,2),out farElbow,out farFist);
                    Swing(phase+0.22f+Mathf.PI,lean+new V(-4,2),out elbow,out fist);
                    phase*=2;
                    tail=17;
                    break;
                case PlayerAnim.Air:
                    if(i>=6)
                    {
                        hip.y+=i==6 ? 4 : 2;
                        lean.x=4;
                        knee=new V(46,79);
                        backKnee=new V(56,77);
                        elbow=new V(-9,-2); fist=new V(-13,3);
                    }
                    else
                    {
                        float up=i<3 ? i*0.5f : (5-i)/3f;
                        hip.y=68+Mathf.RoundToInt(2-3*up);
                        knee=hip+new V(-4,7); ankle=knee+new V(-6,4);
                        toe=new V(2,4);
                        backKnee=hip+new V(8,4-5*up); backAnkle=backKnee+new V(-2,8);
                        elbow=new V(-9,-5); fist=new V(-15,-3+6*up);
                        farElbow=new V(9,-7-5*up); farFist=new V(15,-6-12*up);
                    }
                    tail=15;
                    break;
                case PlayerAnim.Fly:
                    hip=new V(42,64+bob);
                    lean=new V(9,-5);
                    knee=hip+new V(-8,4); ankle=knee+new V(-8,2+bob);
                    backKnee=hip+new V(-2,8); backAnkle=backKnee+new V(-8,3-bob);
                    toe=backToe=new V(-3,3);
                    elbow=new V(-2,0); fist=new V(-9,1+bob);
                    farElbow=new V(18,-5); farFist=new V(25,-6);
                    tail=21;
                    break;
                case PlayerAnim.Rise:
                case PlayerAnim.Hover:
                    bool rise=state==PlayerAnim.Rise;
                    hip.y=65+bob;
                    knee=hip+new V(-2,8); ankle=knee+new V(-3,7);
                    backKnee=hip+new V(7,rise ? 6 : 1);
                    backAnkle=backKnee+new V(-2,8+bob);
                    toe=backToe=new V(2,4);
                    elbow=new V(-7,-1); fist=new V(-6,5+bob);
                    farElbow=rise ? new V(10,-12) : new V(10,-2);
                    farFist=rise ? new V(13,-20) : new V(13,3-bob);
                    break;
                case PlayerAnim.Punch:
                    lean.x+=4*hit;
                    elbow=V.Lerp(elbow,new V(10,-6),hit);
                    fist=V.Lerp(fist,new V(21,-7),hit);
                    farFist=V.Lerp(farFist,new V(10,-5),hit);
                    break;
                case PlayerAnim.Kick:
                    hip.x-=4*hit;
                    lean.x-=4*hit;
                    backKnee=V.Lerp(backKnee,new V(54,65),hit);
                    backAnkle=V.Lerp(backAnkle,new V(65,62),hit);
                    backToe=V.Lerp(backToe,new V(3,-3),hit);
                    fist=V.Lerp(fist,new V(-12,2),hit);
                    break;
                case PlayerAnim.Finisher:
                    hip.y-=12*hit;
                    knee+=new V(-1,-12)*hit; ankle+=new V(-3,-13)*hit;
                    backKnee+=new V(0,-18)*hit; backAnkle+=new V(-4,-18)*hit;
                    farElbow=V.Lerp(farElbow,new V(11,-12),hit);
                    farFist=V.Lerp(farFist,new V(14,-22),hit);
                    break;
                case PlayerAnim.Cast:
                    elbow=V.Lerp(elbow,new V(6,-2),hit);
                    fist=V.Lerp(fist,new V(15,-4),hit);
                    farFist+=new V(4,-3)*hit;
                    break;
                case PlayerAnim.Hurt:
                    float recoil=1-i/(count-1f);
                    lean.x-=7*recoil;
                    hip.y+=3*hit;
                    fist+=new V(-11,7)*recoil;
                    farFist+=new V(-2,8)*recoil;
                    blink=i<3;
                    break;
            }
            V neck=hip+lean;
            Leg(c,hip,backKnee,backAnkle,backAnkle+backToe,false);
            Leg(c,hip,knee,ankle,ankle+toe,true);
            Arm(c,neck+new V(4,2),hip+farElbow,hip+farFist,false);
            Coat(c,hip,neck,phase,tail);
            Arm(c,neck+new V(-4,2),hip+elbow,hip+fist,true);
            Face(c,neck,blink);
            return c;
        }

        public static PixelCanvas Portrait()
        {
            var idle=Pose(PlayerAnim.Idle,0,12);
            var portrait=new PixelCanvas(56,84);
            for(int y=0;y<42;y++)
            for(int x=0;x<28;x++)
                portrait.FillRect(x*2,y*2,2,2,idle.Get(34+x,17+y));
            return portrait;
        }
    }
}
#endif
