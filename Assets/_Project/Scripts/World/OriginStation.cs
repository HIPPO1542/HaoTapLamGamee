using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Placeholder;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Sân ga dùng nền, camera và đoạn đất phẳng của Map_Lang.</summary>
    public sealed class OriginStation : MonoBehaviour
    {
        private Transform _boat, _sphere;
        private SpriteRenderer _mirror;
        private OriginSettings _data;
        private int _reflection = -1;

        public void Build(OriginSettings data)
        {
            _data = data;
            Transform scenery = transform.Find("Canh");
            var clerk = scenery.Find("NPC_Shop").GetComponent<SpriteRenderer>().sprite;
            scenery.gameObject.SetActive(false);
            transform.Find("Exits").gameObject.SetActive(false);
            var art = gameObject.AddComponent<OriginArt>();
            art.PaintStation();
            _boat = Place("Thuyền mây", art.Boat,-7.1f,1.35f,1.2f,1).transform;
            Place("Bàn thư",art.Desk,-3.3f,0.48f,1,6);
            Place("Vân Chi",clerk,-3.3f,0.9f,1,4).gameObject.AddComponent<NpcIdle>();
            var pilot = Place("Lâm Phong",data.Elder,6.5f,0.9f,1,4);
            pilot.flipX = true;
            pilot.gameObject.AddComponent<NpcIdle>();
            Place("Thuyền xuất bến",art.Boat,8.4f,1.4f,1,1).flipX = true;
            WorldLabel.Create(transform,"Vân Chi • Trạm trưởng",new Vector3(-3.3f,2.55f),Color.white,28);
            WorldLabel.Create(transform,"Lâm Phong • Hoa tiêu",new Vector3(6.5f,2.55f),Color.white,28);
            WorldLabel.Create(transform,"VÂN MÔN",new Vector3(1.5f,4.4f),new Color32(255,223,142,255),28);
            _mirror = Place("Ngũ hành",data.Element(ElementType.Kim).Icon,1.5f,2.5f,1,6);
            _sphere = _mirror.transform;
            for (int i=0;i<5;i++)
            {
                var icon = data.Element((ElementType)i).Icon;
                Place("Dấu bến",icon,-0.5f+i,0.64f,0.6f/icon.bounds.size.x,2);
            }
            foreach (float x in new[] {-10f,10f})
            {
                var wall = new GameObject("Mép sân ga").AddComponent<BoxCollider2D>();
                wall.transform.SetParent(transform,false);
                wall.transform.position = new Vector3(x,0,0);
                wall.size = new Vector2(0.6f,60);
            }
        }

        private SpriteRenderer Place(string title, Sprite sprite, float x, float y, float scale, int layer)
        {
            var sr = new GameObject(title).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform,false);
            sr.transform.position = new Vector3(x,y);
            sr.sprite = sprite;
            sr.transform.localScale = Vector3.one*scale;
            sr.sortingOrder = layer;
            return sr;
        }

        private void Update()
        {
            float wave = Mathf.Sin(Time.time * 2f);
            _boat.position = new Vector3(-7.1f,1.35f+wave*0.09f);
            _sphere.position = new Vector3(1.5f,2.5f-wave*0.16f);
            int index = (int)(Time.time/2)%5;
            if (index == _reflection) return;
            _reflection = index;
            _mirror.sprite = _data.Element((ElementType)index).Icon;
            _sphere.localScale = Vector3.one * (1.8f/_mirror.sprite.bounds.size.x);
        }
    }
}
