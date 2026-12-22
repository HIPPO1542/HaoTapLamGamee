using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Trục đường, nhịp cầu và địa chỉ ở từng quê. Mọi tọa độ đứng đều lấy cao độ từ cùng mặt cắt.</summary>
    public sealed class VillageLayout
    {
        public readonly ElementType Type;
        public readonly Vector2[] Path;
        public readonly float Smith, Shop, Dock, Courier, Elder, First, Second, Mentor, Yard;
        public readonly Vector2 Span;
        public const float WoodRight = 60f;
        public float Valve => 30f;
        public float Cart => Yard - 2.35f;
        public float Post(int i, int count) => count == 1 ? Yard : Yard - 1.6f + 1.6f*i;

        private VillageLayout(ElementType type, float smith, float shop, float dock, float courier,
            float elder, float first, float second, float mentor, float yard,
            float from, float to, params float[] points)
        {
            Type = type;
            Smith = smith;
            Shop = shop;
            Dock = dock;
            Courier = courier;
            Elder = elder;
            First = first;
            Second = second;
            Mentor = mentor;
            Yard = yard;
            Span = new Vector2(from,to);
            Path = new Vector2[points.Length/2];
            for (int i = 0; i < Path.Length; i++) Path[i] = new Vector2(points[2*i],points[2*i+1]);
        }

        public float Height(float x)
        {
            for (int i = 1; i < Path.Length; i++)
            {
                Vector2 a = Path[i-1], b = Path[i];
                if (x <= b.x) return Mathf.Lerp(a.y,b.y,Mathf.InverseLerp(a.x,b.x,x));
            }
            return Path[Path.Length-1].y;
        }

        public Vector3 Standing(float x) => new Vector3(x, Height(x)+0.8f);

        public static VillageLayout For(ElementType type) => type switch
        {
            // Sườn núi đi lên lầu chuông. Cầu dây võng bắc qua biển mây.
            ElementType.Kim => new VillageLayout(type, -4.4f,3.4f,9,13,19,22.8f,27.7f,50,54, 21,29,
                -12,0, -2,0, 1,1.25f, 6,1.25f, 10,2.75f, 21,2.75f, 24,2.5f, 26,2.5f, 29,2.75f, 32,1.8f, 39,1.8f, 44,3.6f, 62,3.6f),
            // Hiệu thuốc trên đồi trái. Suối giữa rừng dẫn đến bến và vườn ươm.
            ElementType.Moc => new VillageLayout(type, 4,-5,26,22,11,15.8f,19,48.6f,54.2f, 14,20,
                -12,2.5f, -2,2.5f, 1,1, 6,1, 8,2.25f, 13,2.25f, 16,0.5f, 22,0.5f, 25,1.4f, 27,1.4f, 29.5f,0, 35,0, 40,1.8f, 43,1.8f, 47,0.5f, 62,0.5f),
            // Làng chài mở ra ngay ở bến. Lối cầu gỗ bám mép nước rồi lên nhà guồng.
            ElementType.Thuy => new VillageLayout(type, 13,4,-5,-1,18,21.8f,27.5f,49,54, -12,62,
                -12,0, 7,0, 10,1.5f, 15.5f,1.5f, 18,0, 30,0, 32,1.25f, 39,1.25f, 42,0, 62,0),
            // Sân võ phía tây. Từ bến ở vành núi đi xuống thung lũng lò nung.
            ElementType.Hoa => new VillageLayout(type, 7,51,25,29,20,16,11,0,-4, 22,28,
                -12,2.8f, 1.7f,2.8f, 5.6f,0.45f, 9,0.45f, 11,0, 20,0, 25,3, 29,3, 33,1.2f, 39,1.2f, 44,0, 62,0),
            // Qua cổng thành rồi vượt cầu đá cao đến tháp canh.
            _ => new VillageLayout(type, 22,0,-6,-2.6f,7,10,16,50,54, 10,17,
                -12,0, 2,0, 5,2, 10,2, 13,2.8f, 17,2, 19,1.4f, 25,1.4f, 29,3.6f, 39,3.6f, 44,1.5f, 62,1.5f)
        };
    }
}
