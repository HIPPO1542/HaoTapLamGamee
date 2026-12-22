#if UNITY_EDITOR
using UnityEngine;
using MaPhap.Player;

namespace MaPhap.Placeholder
{
    // Pose the sample character on a 96 px canvas. Coordinates below start at the top.
    public static class StrideArt
    {
        // Một bước kéo dài tám khung. Lúc trụ, giày lùi 5–6 px/khung theo tốc độ chạy.
        private static readonly int[] Hip = {66,67,68,68,67,66,65,65};
        private static readonly Vector2[] Knee = {
            new(54,75),new(53,76),new(51,77),new(48,78),
            new(44,77),new(41,76),new(39,74),new(39,73),
            new(40,74),new(42,75),new(45,76),new(49,76),
            new(52,74),new(54,72),new(55,71),new(55,73) };
        private static readonly Vector2[] Ankle = {
            new(55,83),new(49,83),new(44,83),new(38,83),
            new(33,82),new(31,78),new(30,74),new(30,71),
            new(32,69),new(34,69),new(36,71),new(39,74),
            new(43,77),new(48,79),new(53,80),new(56,81) };
        private static readonly Vector2[] Toe = {
            new(5,2),new(5,2),new(5,2),new(5,2),
            new(4,3),new(3,4),new(2,5),new(1,5),
            new(0,5),new(0,5),new(1,5),new(2,5),
            new(3,4),new(4,3),new(5,2),new(5,1) };

        private static Color32 Ink(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        private static void Stroke(PixelCanvas c,Vector2 a,Vector2 b,float radius,int rgb)
        {
            int n = Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(a,b)*2));
            for(int i=0;i<=n;i++)
            {
                Vector2 q = Vector2.Lerp(a,b,(float)i/n);
                c.FillEllipse(q.x+0.5f,95.5f-q.y,radius,radius,Ink(rgb));
            }
        }

        private static void Leg(PixelCanvas c,int frame,int waist,bool near)
        {
            Vector2 hip = new Vector2(46,waist+1);
            Vector2 ankle = Ankle[frame], knee = Knee[frame];
            int shade = near ? 0x28222a : 0x19151c;
            int cloth = near ? 0x40383b : 0x2e2629;
            int light = near ? 0x5b5050 : 0x403838;
            Stroke(c,hip,knee,4.2f,0x140f16);
            Stroke(c,knee,ankle,3.3f,0x140f16);
            Stroke(c,hip,knee,3.45f,shade);
            Stroke(c,knee,ankle,2.65f,shade);
            Stroke(c,hip-Vector2.up,knee-Vector2.up,2.35f,cloth);
            Stroke(c,knee,Vector2.Lerp(knee,ankle,0.74f),2.1f,cloth);
            Stroke(c,knee-Vector2.up*2,knee+new Vector2(1,-1),0.82f,light);
            Stroke(c,knee+new Vector2(-2,1),knee+new Vector2(1,0),0.7f,shade);
            Vector2 tip = ankle + Toe[frame];
            Stroke(c,ankle,tip,2.55f,0x170f15);
            Stroke(c,ankle,tip,1.75f,near ? 0x87422b : 0x562c23);
            Stroke(c,ankle-Vector2.up,ankle+Vector2.right,1.12f,near ? 0xd07c43 : 0x925334);
        }

        private static void Arm(PixelCanvas c,int frame,int waist,bool near)
        {
            // Hai đoạn tay giữ chiều dài cố định. Cẳng tay trễ một nhịp so với vai.
            float a = (frame+0.65f)*Mathf.PI/8;
            float upper = (44*Mathf.Cos(a)-9)*Mathf.Deg2Rad;
            float lower = (48*Mathf.Cos(a-0.32f)-7)*Mathf.Deg2Rad;
            var shoulder = new Vector2(near ? 45 : 50,waist-10);
            var elbow = shoulder+new Vector2(Mathf.Sin(upper),Mathf.Cos(upper))*8;
            var fist = elbow+new Vector2(Mathf.Cos(lower),-Mathf.Sin(lower))*7;
            Stroke(c,shoulder,elbow,3.2f,0x291e24);
            Stroke(c,elbow,fist,2.65f,0x291e24);
            Stroke(c,shoulder,elbow,2.35f,near?0xbab4ad:0x877b77);
            Stroke(c,shoulder-Vector2.up,Vector2.Lerp(shoulder,elbow,0.7f)-Vector2.up,1.4f,near?0xfff7e8:0xccc5b8);
            Stroke(c,elbow,fist,1.95f,0x9b6951);
            Stroke(c,Vector2.Lerp(elbow,fist,0.34f),fist,2f,near?0xf5efde:0xbfb5a9);
            Stroke(c,fist,fist+Vector2.right,2.7f,0x452328);
            Stroke(c,fist,fist+Vector2.right,1.85f,near?0xf5b16f:0xca8354);
            Stroke(c,fist-Vector2.up,fist+new Vector2(1,-1),0.7f,0xffdfa3);
        }

        private static void Ribbon(PixelCanvas c,int x,int y,float phase,int length)
        {
            for(int tail=0;tail<2;tail++)
            for(int j=length;j>=0;j--)
            {
                float u = (float)j/length;
                int dy = Mathf.RoundToInt(u*(Mathf.Sin(phase-u*4+tail)*3.1f+tail*5-2));
                int px = x-j+tail*2, py = 95-y-dy;
                c.FillRect(px,py-1,1,3,Ink(0x631624));
                c.Set(px,py,Ink(0xd52521));
                if(u<0.84f) c.Set(px,py+1,Ink(0xff5a30));
            }
        }

        // Accents between the hand-drawn keys. Keep the planted boot and the impact key fixed.
        public static PixelCanvas Accent(PlayerAnim state, Color32[] pixels, int i, int count)
        {
            var c = new PixelCanvas(96,96);
            bool airborne = state==PlayerAnim.Rise || state==PlayerAnim.Air && i<6;
            int lean = state==PlayerAnim.Hurt ? -2 : i==1 ? 2 : i>=count-3 ? -1 : 1;
            for(int y=0;y<96;y++)
            for(int x=0;x<96;x++)
            {
                Color32 color=pixels[y*96+x];
                if(color.a==0) continue;
                int dx=0, dy=0;
                if(i%2==1)
                {
                    // The rising finisher has a short hang at the apex, then a much faster fall.
                    if(state==PlayerAnim.Finisher && i<8)
                        dy=i switch { 1=>10,3=>3,5=>-5,_=>-10 };
                    else if(airborne) dy=state==PlayerAnim.Rise ? 1 : i switch { 1=>5,3=>1,_=>-3 };
                    else if(y>=24) dx=lean;
                    if(state==PlayerAnim.Punch && i==5 && x>54 && y>29 && y<42)
                        dx-=Mathf.Min(3,(x-54)/3);
                    if(state==PlayerAnim.Kick && x>54 && y>=30)
                        dy+=Mathf.Clamp((x-54)/3,0,2)*(i==1 ? 1 : i==7 ? -1 : 0);
                    if(y>=18 && y<24 && !airborne && state!=PlayerAnim.Finisher) dx=Mathf.RoundToInt(lean*(y-17)/7f);
                    if(y>16 && color.r>2*color.g && x<39) dy+=1;
                }
                c.Set(x+dx,y+dy,color);
            }
            if(state==PlayerAnim.Punch && i==1)
            {
                // Lead with the elbow and keep a continuous sleeve until the fist opens out.
                Vector2 elbow=new Vector2(55,63), wrist=new Vector2(62,61);
                Stroke(c,elbow,wrist,2.6f,0x231822);
                Stroke(c,elbow,wrist,1.8f,0xc3a28a);
                Stroke(c,elbow-Vector2.up,wrist-Vector2.up,0.8f,0xfff2d6);
                Stroke(c,wrist,wrist+Vector2.right,2.8f,0x301d20);
                Stroke(c,wrist,wrist+Vector2.right,1.9f,0xedaa6f);
                Stroke(c,wrist-Vector2.up,wrist+new Vector2(1,-1),0.8f,0xffdfac);
            }
            return c;
        }

        public static PixelCanvas Pose(PlayerAnim state,Color32[] source,int i,int count)
        {
            var c = new PixelCanvas(96,96);
            bool run=state==PlayerAnim.Run, fly=state==PlayerAnim.Fly, idle=state==PlayerAnim.Idle;
            float phase = i*2*Mathf.PI/count;
            if(run) return Run(c,source,i,phase);
            int dy = Mathf.RoundToInt((idle?1.1f:2.1f)*Mathf.Sin(phase));
            if(!idle) Ribbon(c,fly?40:43,65+dy,phase,fly?19:14);
            for(int y=0;y<96;y++)
            for(int x=0;x<96;x++)
            {
                var color=source[(95-y)*96+x];
                if(color.a==0) continue;
                if(fly && x<39 && y<=68 || state==PlayerAnim.Hover && x<42 && y<=70) continue;
                int shift = idle && y>=67 ? 0:dy;
                // Keep the stance planted while the fist and the ends of the sash settle.
                if(idle && x>=54 && y<=63 && y>=55)
                    shift += Mathf.RoundToInt(Mathf.Cos(phase));
                int swing = idle && y>=69 && x>53 && color.r>color.g*2
                    ? Mathf.RoundToInt((y-68)*0.32f*Mathf.Sin(phase-(y-68)*0.35f)):0;
                c.Set(x+swing,95-y-shift,color);
                if(idle && dy<0 && y==66) c.Set(x,95-y,color);
                if(idle && x>=54 && y==63) c.Set(x,95-y-dy,color);
            }
            return c;
        }

        private static PixelCanvas Run(PixelCanvas c, Color32[] idle, int i, float phase)
        {
            int waist=Hip[i%8];
            Leg(c,(i+8)%16,waist,false);
            Leg(c,i,waist,true);
            Arm(c,i,waist,false);
            Ribbon(c,43,waist,phase*2,16);

            // Ngực chỉ nhô hơn hông một pixel. Cổ áo nối với cằm của tư thế đứng.
            var chest=new Vector2(48,waist-10);
            var belt=new Vector2(47,waist-2);
            Stroke(c,chest,belt,5.6f,0x291e24);
            Stroke(c,chest,belt,4.7f,0x9c8580);
            Stroke(c,chest,belt+Vector2.right,3.9f,0xd2c6b9);
            Stroke(c,chest+Vector2.right,belt+new Vector2(2,-2),2.9f,0xfff6e2);
            Stroke(c,belt+new Vector2(-4,-2),belt+new Vector2(1,-1),1,0x82706c);
            c.FillRect(41,95-waist-1,11,3,Ink(0x681422));
            c.FillRect(42,95-waist,10,2,Ink(0xc82421));
            c.FillRect(47,95-waist+1,4,1,Ink(0xff6c38));

            int lift=66-waist;
            for(int y=40;y<=57;y++)
            for(int x=39;x<=56;x++)
            {
                if(y>53 && (x<44 || x>53) || y==57 && x<47) continue;
                Color32 pixel=idle[(95-y)*96+x];
                if(pixel.a!=0) c.Set(x+1,95-y+lift,pixel);
            }
            Arm(c,(i+8)%16,waist,true);
            return c;
        }
    }
}
#endif
