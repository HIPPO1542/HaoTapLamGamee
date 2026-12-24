using UnityEngine;

namespace MaPhap.Placeholder
{
    // Khoảng cách tới trục xương cho phép vuốt nhỏ khớp và tô bóng liền trên lưới pixel.
    internal static class PetLimb
    {
        internal static void Paint(PixelCanvas c, Vector2 a, Vector2 b, float start, float end,
            Color32 edge, Color32 mid, Color32 light)
        {
            Vector2 axis = b-a;
            float length = Mathf.Max(.01f,axis.sqrMagnitude);
            float pad = Mathf.Max(start,end)+1;
            Vector2 min = Vector2.Min(a,b)-Vector2.one*pad;
            Vector2 max = Vector2.Max(a,b)+Vector2.one*pad;
            for (int y=Mathf.Max(0,(int)min.y); y<=max.y && y<c.Height; y++)
            for (int x=Mathf.Max(0,(int)min.x); x<=max.x && x<c.Width; x++)
            {
                Vector2 local = new Vector2(x,y)-a;
                float t = Mathf.Clamp01(Vector2.Dot(local,axis)/length);
                Vector2 delta = local-axis*t;
                float distance = Mathf.Lerp(start,end,t)-delta.magnitude;
                if (distance < -.4f) continue;
                var color = Color32.Lerp(mid,light,.52f + .42f*delta.x + .25f*delta.y);
                color = Color32.Lerp(edge,color,distance+.12f);
                var under = c.Get(x,y);
                if (under.a == 0) color.a = (byte)(255*Mathf.Clamp01(distance+.55f));
                else color = Color32.Lerp(under,color,distance+.45f);
                c.Set(x,y,color);
            }
        }
    }
}
