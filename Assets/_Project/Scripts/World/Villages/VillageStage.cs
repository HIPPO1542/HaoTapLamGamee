using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Placeholder;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Cảnh và mặt đường của một làng. Map_Lang cung cấp khung camera, cổng và NPC.</summary>
    [DefaultExecutionOrder(105)]
    public sealed class VillageStage : MonoBehaviour
    {
        private VillageLayout _map;
        private OriginSettings.VillageSprites _art;
        private SpriteRenderer _sky;
        private Camera _camera;
        private Transform _old, _ship;
        private float _shipY;
        private Sprite _plaque;
        public Sprite Panorama => _sky.sprite;

        internal static void MoveGate(Transform map)
        {
            foreach (var exit in map.GetComponentsInChildren<MapExit>())
                if (exit.name == "Exit_CongLang")
                    exit.transform.position = new Vector3(VillageLayout.WoodRight-0.3f,exit.transform.position.y);
        }

        public void Build(OriginJourney owner, VillageLayout layout)
        {
            _map=layout;
            bool wood=layout.Type==ElementType.Moc;
            MoveGate(transform);
            GetComponent<MapInfo>().ExtendRight(VillageLayout.WoodRight);
            var data=owner.Data;
            var lore=owner.Lore;
            _art=data.Village(_map.Type);
            _old=transform.Find("Canh");
            _old.gameObject.SetActive(false);
            transform.Find("L6_Ground").gameObject.SetActive(false);
            transform.Find("Parallax").gameObject.SetActive(false);
            _camera=Camera.main;
            _sky=Place("Toàn cảnh",_art.panorama,15,1,-100);
            if (wood) _sky.color = new Color32(194,220,211,255);
            PlaceSky(_camera,_sky,25);
            var floor = new GameObject("Đường làng");
            floor.transform.SetParent(transform,false);
            floor.AddComponent<VillageGround>().Draw(layout);
            var path = new Vector2[layout.Path.Length+2];
            layout.Path.CopyTo(path,0);
            path[path.Length-2] = new Vector2(layout.Path[layout.Path.Length-1].x,-6);
            path[path.Length-1] = new Vector2(-12,-6);
            gameObject.AddComponent<PolygonCollider2D>().SetPath(0,path);
            foreach (var exit in GetComponentsInChildren<MapExit>())
            {
                float x=exit.transform.position.x;
                exit.transform.position=new Vector3(x,layout.Standing(exit.ArrivePosition.x).y);
            }

            // Chỉ chuyển các NPC. Không mang collider mái nhà cũ sang.
            _plaque = Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,1,1),Vector2.one*0.5f,1,0,SpriteMeshType.FullRect);
            Npc("Thợ Rèn",lore.Smith,"Thợ rèn",layout.Smith);
            Npc("Shop",lore.Shop,"Tiệm",layout.Shop);
            Npc("Thương Hội",lore.Courier,"Coi bến",layout.Courier);
            NpcIdle.Attach(Place(lore.Mentor,_art.mentor,layout.Mentor,1.68f,5));
            Sign(lore.Mentor+" • Đạo sư",layout.Mentor);
            NpcIdle.Attach(Place(lore.Elder,_art.elder,layout.Elder,1.68f,5));
            Sign(lore.Elder+" • Trưởng làng",layout.Elder);
            Sign("Bến Vân Môn",layout.Dock,layout.Type==ElementType.Thuy ? 4.65f : 3.96f);
            House("Lò rèn",_art.smith,layout.Smith-0.18f,layout.Type==ElementType.Moc ? 5.8f : 4.65f,0.8f);
            House("Tiệm",_art.shop,layout.Shop+0.28f,layout.Type==ElementType.Moc ? 5.35f : 4.12f,0.78f);

            var ferry=layout.Type==ElementType.Thuy ? _art.landmark : data.Ferry;
            _ship=Place("Thuyền mây",ferry,layout.Dock,layout.Type==ElementType.Thuy ? 5.2f : 3.45f,-12,layout.Type==ElementType.Thuy ? -0.33f : 0.35f).transform;
            _shipY=_ship.position.y;

            if (!wood)
            {
                Tree(44,5.2f,true);
                Tree(58,4.3f);
                Detail(41,0.92f);
                Detail(47,1.12f);
                Detail(56,1.3f);
            }
            // Dùng lại hình từ làng gốc, chỉ dựng lớp cảnh phía sau đường đi.
            void Roadside(string key, float x, float height, bool flip = false)
            {
                var source = _old.Find(key);
                if (!source || !source.TryGetComponent<SpriteRenderer>(out var original)) return;
                var sprite = original.sprite;
                float half = height * sprite.bounds.extents.x / sprite.bounds.size.y;
                float y = Mathf.Min(layout.Height(x - half), layout.Height(x + half), layout.Height(x));
                Place(key, sprite, x, height, -14, y - layout.Height(x) - .06f, flip);
            }

            switch (layout.Type)
            {
                case ElementType.Kim:
                    Tree(-9,4.2f); Tree(-0.6f,5.8f,true); Tree(13.5f,4.6f); Tree(29.8f,4,true); Tree(41,4);
                    Roadside("DenLong", 29.3f, 2.25f);
                    Roadside("Nha_ThuongHoi", 35.3f, 4.4f);
                    Roadside("ThungGo", 33.1f, .93f);
                    Roadside("DenLong", 38.3f, 2.1f, true);
                    Detail(37.6f, 1.18f);
                    House("Lầu chuông",_art.landmark,18,6.3f,0.75f);
                    House("Võ đường",_art.hall,layout.Mentor,5.3f,0.72f);
                    Detail(22.8f,2.45f); Detail(27.7f,1.85f);
                    break;
                case ElementType.Moc:
                    Tree(-10,6.2f); Tree(-1,5.2f,true); Tree(21.8f,6.5f); Tree(36,6.6f,true); Tree(45,5.8f); Tree(59,6.2f,true);
                    Place("Trúc",data.Bamboo,39.7f,5.4f,-23,-0.6f);
                    Place("Trúc",data.Bamboo,42.5f,4.5f,-22,-0.4f,true);
                    Detail(34,1.1f); Detail(46,1.2f); Detail(57.5f,0.92f);
                    Place("Rặng trúc",data.Bamboo,7.8f,6.6f,-23,-1.1f);
                    Place("Trúc bờ suối",data.Bamboo,20.65f,3.1f,-21,-0.18f);
                    House("Cổ thụ",_art.landmark,11,7.5f,0.55f);
                    House("Nhà sàn",_art.hall,layout.Mentor-0.2f,6.35f,0.53f);
                    Detail(-7.5f,1); Detail(15.8f,0.95f); Detail(19,1.16f);
                    Place("Trúc vườn ươm", data.Bamboo, 32.4f, 4.6f, -24, -.42f, true);
                    Roadside("HoaDong", 28.9f, .68f);
                    Roadside("XeRau", 33.1f, 1.32f, true);
                    Roadside("HoaDong", 36.9f, .75f, true);
                    Roadside("LauSay", 41.4f, 1.05f);
                    Place("Giếng tưới",data.Well,layout.Valve,1.6f,-2,-0.05f);
                    Detail(31.5f,0.7f); Detail(39.55f,0.8f);
                    break;
                case ElementType.Thuy:
                    Tree(-9,6); Tree(0.5f,5.25f,true); Tree(9.8f,4.4f); Tree(18.4f,5.8f,true); Tree(40.6f,4.5f);
                    Roadside("LauSay", 29.4f, 1.35f);
                    Tree(32.8f, 5.35f, true);
                    Roadside("ThungGo", 33.6f, 1.15f);
                    Roadside("XeRau", 35.7f, 1.56f);
                    Roadside("ThungGo", 37.3f, .83f, true);
                    Roadside("LauSay", 38.8f, 1.4f, true);
                    Roadside("DenLong", 46f, 2.1f);
                    House("Guồng nước",_art.hall,26.6f,5.35f,0.69f);
                    Detail(-1.9f,1.2f); Detail(7,1.28f); Detail(21.8f,1.5f);
                    break;
                case ElementType.Hoa:
                    Tree(-8.9f,4.2f); Tree(3,5.5f,true); Tree(19.9f,4.5f); Tree(32.8f,5.4f,true); Tree(39,4);
                    Roadside("DenLong", 1.4f, 2.05f);
                    Roadside("ThungGo", 5.95f, .87f);
                    Roadside("XeRau", 34.75f, 1.43f, true);
                    Roadside("ThungGo", 36.3f, 1.05f);
                    Detail(37.6f, 1.4f);
                    House("Lò gốm",_art.landmark,16,5.65f,0.68f);
                    House("Võ đường",_art.hall,-1,5.65f,0.72f);
                    Detail(11,2.5f); Detail(13.1f,1.8f);
                    break;
                default:
                    Tree(-9,5.8f); Tree(3.2f,4.2f,true); Tree(19,5.4f); Tree(26.2f,5.3f); Tree(40,4.5f,true);
                    Roadside("DenLong", 29.7f, 2.3f);
                    Roadside("ThungGo", 31.1f, 1.18f, true);
                    Tree(32.2f, 5.6f, true);
                    Roadside("Nha_ThuongHoi", 35.7f, 4.85f, true);
                    Detail(38.2f, 1.38f);
                    House("Cổng thành",_art.landmark,7.5f,4.45f,0.78f);
                    House("Tháp canh",_art.hall,layout.Mentor-1,6,0.82f);
                    Detail(10,2.25f); Detail(16,2.25f);
                    var cart=_old.Find("XeRau");
                    if (cart) Place("Xe hàng",cart.GetComponent<SpriteRenderer>().sprite,layout.Cart,1.1f,2);
                    break;
            }
        }

        internal static void PlaceSky(Camera camera, SpriteRenderer sky, float center = 15, float zoom = 1, bool layered = true)
        {
            Vector3 eye=camera.transform.position;
            float height=2*camera.orthographicSize;
            float width=height*camera.aspect;
            Vector2 bounds = sky.sprite.bounds.size;
            float scale=Mathf.Max((height+1.6f)/bounds.y,(width+(layered ? 3.2f : 2f))/bounds.x)*zoom;
            sky.transform.localScale=Vector3.one*scale;
            float shift=Mathf.Max(0,(bounds.x*scale-width)/2-0.1f);
            float lift=Mathf.Max(0,(bounds.y*scale-height)/2-0.1f);
            // Phân đều phần dư của ảnh theo toàn tuyến, không khựng ở hai đầu.
            float travel = Mathf.Max(1, center + 10f - width * .5f);
            float rate = layered ? Mathf.Min(.19f, shift / travel) : .56f;
            sky.transform.position=new Vector3(eye.x-Mathf.Clamp((eye.x-center)*rate,-shift,shift),
                eye.y+Mathf.Clamp((7-eye.y)*0.16f,-lift,lift),0);
        }

        private void LateUpdate()
        {
            PlaceSky(_camera,_sky,25);
            _ship.position=new Vector3(_map.Dock,_shipY+Mathf.Sin(Time.time*1.9f)*0.08f,0);
        }

        private SpriteRenderer Place(string title,Sprite sprite,float x,float height,int layer,float lift=0,bool flip=false)
        {
            var sr=new GameObject(title).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform,false);
            sr.sprite=sprite;
            sr.flipX=flip;
            sr.sortingOrder=layer;
            float scale=height/sprite.bounds.size.y;
            sr.transform.localScale=Vector3.one*scale;
            sr.transform.position=new Vector3(x,_map.Height(x)+lift-sprite.bounds.min.y*scale,0);
            return sr;
        }

        private void Tree(float x,float h,bool flip=false)
        {
            float baseY=Mathf.Min(_map.Height(x-1.7f),_map.Height(x+1.7f),_map.Height(x));
            Place("Tán cây",_art.tree,x,h,-26,baseY-_map.Height(x)-0.12f,flip);
        }
        private void Detail(float x,float h)
        {
            float baseY=Mathf.Min(_map.Height(x-h*0.48f),_map.Height(x+h*0.48f),_map.Height(x));
            Place("Cảnh vật",_art.prop,x,h,-4,baseY-_map.Height(x)-0.045f);
        }

        private void Sign(string title,float x,float lift=2.72f)
        {
            float y=_map.Height(x)+lift;
            var text=WorldLabel.Create(transform,title,new Vector3(x,y),new Color32(255,242,193,255),25);
            text.characterSize=0.058f;
            text.fontStyle=FontStyle.Normal;
            var back=Place("Biển tên",_plaque,x,0.48f,24);
            back.color=_map.Type==ElementType.Moc ? new Color32(19,42,39,226) : new Color32(29,25,43,204);
            back.transform.position=new Vector3(x,y);
            back.transform.localScale=new Vector3(text.GetComponent<Renderer>().bounds.size.x+0.36f,0.49f,1);
        }

        private void Npc(string key,string name,string role,float x)
        {
            var sprite=_old.Find("NPC_"+key).GetComponent<SpriteRenderer>().sprite;
            NpcIdle.Attach(Place(name,sprite,x,1.6f,5),key=="Thợ Rèn");
            Sign(name+" • "+role,x);
        }

        private void House(string title,Sprite sprite,float x,float height,float roof)
        {
            var sr=Place(title,sprite,x,height,-10,-0.11f);
            float y=_map.Height(x)+height*roof;
            var go=new GameObject(title+" • Mái");
            go.transform.SetParent(transform,false);
            go.transform.position=new Vector3(x,y-0.1f);
            var ledge=go.AddComponent<BoxCollider2D>();
            ledge.size=new Vector2(sr.bounds.size.x*0.68f,0.2f);
            ledge.usedByEffector=true;
            go.AddComponent<PlatformEffector2D>().surfaceArc=160f;
        }

        private void OnDestroy()
        {
            if (_plaque!=null) Destroy(_plaque);
        }
    }
}
