#if UNITY_EDITOR
using UnityEngine;
using MaPhap.Player;

namespace MaPhap.Placeholder
{
    // Pose the sample character on a 96 px canvas. Coordinates below start at the top.
    public static class StrideArt
    {
        private static readonly int[] StepX = {12,7,1,-5,-10,-14,-17,-16,-14,-12,-9,-5,0,5,10,13};
        private static readonly int[] StepY = {83,83,83,82,80,77,74,72,71,71,72,73,74,76,79,81};
        private static readonly int[] Hip = {68,69,70,70,68,66,65,66};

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
            Vector2 hip = new Vector2(42,waist+2);
            Vector2 ankle = new Vector2(42+StepX[frame],StepY[frame]);
            Vector2 d = ankle-hip;
            Vector2 knee = (hip+ankle)*0.5f + new Vector2(d.y,-d.x).normalized *
                Mathf.Sqrt(Mathf.Max(0,81-d.sqrMagnitude*0.25f));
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
            Vector2 tip = ankle + (frame>=4 && frame<12 ? new Vector2(-2,4) : new Vector2(4,2));
            Stroke(c,ankle,tip,2.55f,0x170f15);
            Stroke(c,ankle,tip,1.75f,near ? 0x87422b : 0x562c23);
            Stroke(c,ankle-Vector2.up,ankle+Vector2.right,1.12f,near ? 0xd07c43 : 0x925334);
        }

        private static void Arm(PixelCanvas c,int frame,int waist,bool near)
        {
            float a = frame*Mathf.PI/8;
            var shoulder = new Vector2(near?42:47,waist-9);
            var elbow = shoulder+new Vector2(7*Mathf.Cos(a),4+2*Mathf.Sin(a));
            var fist = elbow+new Vector2(6,-1-5*Mathf.Cos(a));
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

        public static PixelCanvas Pose(PlayerAnim state,Color32[] source,int i,int count)
        {
            var c = new PixelCanvas(96,96);
            bool run=state==PlayerAnim.Run, fly=state==PlayerAnim.Fly, idle=state==PlayerAnim.Idle;
            float phase = i*2*Mathf.PI/count;
            int dy = run ? Hip[i%8]-69 : Mathf.RoundToInt((idle?1.1f:2.1f)*Mathf.Sin(phase));
            if(run)
            {
                Leg(c,(i+8)%16,69+dy,false);
                Leg(c,i,69+dy,true);
                Arm(c,i,69+dy,false);
                Ribbon(c,40,69+dy,phase*2,19);
            }
            else if(!idle) Ribbon(c,fly?40:43,65+dy,phase,fly?19:14);
            for(int y=0;y<96;y++)
            for(int x=0;x<96;x++)
            {
                var color=source[(95-y)*96+x];
                if(color.a==0) continue;
                if(run && (y>69 || y>=58 && (x<39 || x>49 && y>60))) continue;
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
            if(run)
            {
                c.FillRect(38,95-69-dy,10,2,Ink(0xb81e1c));
                Arm(c,(i+8)%16,69+dy,true);
            }
            return c;
        }
    }
}
#endif
