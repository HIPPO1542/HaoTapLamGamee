using System;
using System.Collections.Generic;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Enemies;
using MaPhap.World;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Editor
{
    // Gắn hình khi dựng prefab. Khi chơi chỉ nạp các sprite của khu hiện tại.
    public sealed class AtlasIllustration
    {
        private readonly Dictionary<string, Sprite> _sprites = new();
        private readonly int _zone;

        internal AtlasIllustration(int zone)
        {
            _zone = zone;
            Load("Vista" + (zone - (zone - 7) % 4));
            Load("Light");
            Load("Scenery0");
            Load("Scenery1");
        }

        private void Load(string sheet)
        {
            foreach (var sprite in AssetDatabase.LoadAllAssetsAtPath($"Assets/_Project/Art/World/{sheet}.png").OfType<Sprite>())
                _sprites.Add(sprite.name, sprite);
        }

        internal void Apply(Transform root)
        {
            var layers = root.Find("AtlasLayers");
            var sky = layers.GetChild(0).GetComponent<SpriteRenderer>();
            sky.sprite = _sprites["Zone"+_zone];
            sky.color = _zone is 12 or 26 or 30 or 32 ? new Color32(212,214,233,255) : new Color32(221,228,237,255);
            var sun = layers.GetChild(1).GetComponent<SpriteRenderer>();
            sun.sprite = _sprites["Shafts"];
            sun.color = _zone switch
            {
                12 or 26 or 30 or 32 => new Color32(118,189,255,82),
                14 or 17 or 21 or 28 or 31 or 34 => new Color32(255,188,117,232),
                _ => new Color32(255,247,205,202)
            };
            var fog = layers.GetChild(2).GetComponent<SpriteRenderer>();
            fog.sprite = _sprites["Mist"];
            fog.color = _zone switch
            {
                17 or 21 or 28 or 31 => new Color32(184,93,91,220),
                9 or 18 or 19 or 20 or 23 => new Color32(91,188,164,212),
                12 or 26 or 30 or 32 or 33 => new Color32(92,102,177,206),
                _ => new Color32(189,211,229,209)
            };
            var scenery = root.Find("Canh");
            foreach (var sr in scenery.GetComponentsInChildren<SpriteRenderer>(true))
            {
                var (id,height) = Prop(sr.name);
                // Bụi ven đường xen đá vụn, giữ hai tháp mốc ở pháo đài.
                if (sr.name=="ThapDa" && _zone is >=13 and <=17 && sr.sortingOrder==-6)
                {
                    int phase = Mathf.RoundToInt((sr.transform.localPosition.x+5)/9)%3;
                    (id,height) = phase==0 ? (12,1.05f) : phase==1 ? (30,.95f) : (29,.71f);
                }
                if (id<0) continue;
                float bottom = sr.bounds.min.y;
                var p = sr.transform.position;
                if (height < 2) height *= .85f+.24f*Mathf.Abs(Mathf.Sin(p.x*4.5f));
                sr.sprite = _sprites["Prop"+id];
                sr.transform.localScale = Vector3.one*(height/sr.sprite.bounds.size.y);
                sr.transform.position = new Vector3(p.x,bottom+height*.5f,p.z);
                if (id is 8 or 9 or 10) sr.color=Color.white;
                if (id is 4 or 5 or 6 or 7 or 13) sr.flipX = p.x>WorldAtlas.Right(_zone)*.5f;
                if (_zone==20 && id==19) sr.color=new Color32(166,241,203,255);
            }
            Landmarks(scenery);
            foreach (var enemy in root.GetComponentsInChildren<EnemyController>(true))
            {
                var visual = enemy.transform.Find("Visual").GetComponent<SpriteRenderer>();
                var form = enemy.Definition;
                if (!form.Sprite) throw new InvalidOperationException(form.name);
                visual.sprite = form.Sprite;
                visual.transform.localScale = Vector3.one * form.BodyScale;
                var focus = new SerializedObject(enemy.GetComponent<FocusTarget>());
                focus.FindProperty("_portrait").objectReferenceValue = form.Sprite;
                focus.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private void Landmarks(Transform parent)
        {
            if (parent.Find("Landmarks")) return;
            var group = new GameObject("Landmarks").transform;
            group.SetParent(parent,false);
            void Place(int id,float x,float foot,float height)
            {
                var item = new GameObject(id is 4 or 5 or 6 or 7 ? "Cay_Vung" : "DiemNhan").AddComponent<SpriteRenderer>();
                item.transform.SetParent(group,false);
                item.sprite = _sprites["Prop"+id];
                item.sortingOrder = -34;
                item.flipX = x>WorldAtlas.Right(_zone)*.5f;
                item.transform.localScale = Vector3.one*(height/item.sprite.bounds.size.y);
                item.transform.localPosition = new Vector3(x,foot+height*.5f-.04f);
            }
            switch (_zone)
            {
                case 7: Place(4,-4,0,5.7f); Place(6,28,1.3f,5.3f); Place(4,41,0,4.8f); break;
                case 8: Place(6,1,0,5); Place(6,31,0,5.9f); Place(5,63,0,5.2f); break;
                case 9: Place(9,30,0,4.2f); break;
                case 10: Place(17,4,0,1.8f); Place(5,24,4,4.8f); break;
                case 11: Place(6,4,0,5.4f); Place(5,29,.8f,4.2f); Place(6,60,0,5.8f); Place(6,84,0,4.8f); break;
                case 12: Place(18,8,0,2.6f); Place(18,41,0,3.5f); break;
                case 13: Place(15,24,3,6); Place(28,5,0,3.1f); Place(28,39,.7f,3.1f); break;
                case 14: Place(13,19,0,4.5f); Place(13,59,-1,5.3f); break;
                case 15: Place(11,7,2,4.2f); Place(11,48,2,4.2f); break;
                case 16:
                    for(int n=0;n<5;n++)
                    {
                        float deck=2+n%2;
                        Place(11,-10+n*20,deck-5.9f,5.75f);
                        Place(11,n*20,deck-5.9f,5.75f);
                    }
                    Place(12,-3,2,1); Place(11,12,3,3.7f); Place(12,37,2,1.3f); Place(11,59,3,4.2f);
                    break;
                case 17: Place(11,4,1,4); Place(11,40,1,4); break;
                case 18: Place(28,4,5,2.8f); Place(28,39,5,2.8f); break;
                case 19: Place(19,11,0,1.6f); Place(19,34,0,1.5f); break;
                case 20: Place(13,0,1,5.5f); Place(13,23,2,4); Place(13,50,2,6); break;
                case 21: Place(21,31,4,2.7f); Place(21,68,0,2.3f); break;
                case 22: Place(7,55,1,6); Place(7,77,2,5.4f); break;
                case 23: Place(7,16,0,6); Place(7,39,0,6); break;
                case 24: Place(23,6,1,2.2f); Place(28,38,0,3.5f); break;
                case 25: Place(12,35,2,1.6f); Place(11,51,0,3); break;
                case 26: Place(23,9,1,1.4f); Place(23,45,0,1.7f); break;
                case 27: Place(1,7,0,4); Place(9,41,1,4.9f); Place(1,86,0,4.7f); break;
                case 28: Place(11,14,0,4.1f); Place(11,86,0,4.1f); break;
                case 29: Place(20,1,-.8f,2); Place(20,18,-.25f,2.2f); break;
                case 30: Place(18,4,0,2.5f); Place(18,14,0,2.7f); break;
                case 31: Place(11,-1,.3f,3.8f); Place(11,21,.3f,3.8f); break;
                case 32: Place(23,1,0,1.5f); Place(23,18,0,1.3f); break;
                case 33: Place(28,-1,0,3.2f); Place(28,19,0,3.2f); break;
                case 34: Place(11,-2,1,4); Place(11,22,1,4); break;
            }
        }

        private (int,float) Prop(string key) => key switch
        {
            "CoiXayGio" => (0,5.25f), "Nha_Shop" => (1,4.05f),
            "Nha_ThoRen" => (2,4.7f), "Gieng" => (3,2.3f),
            "Cay_1" => (_zone==9?5:7,_zone==9?5.1f:6.5f),
            "Tram_DichChuyen" => (8,3.15f),
            "Nha_DaoSu" => (9,4.6f), "Nha_ThuongHoi" => (1,4.5f),
            "TruGay" => (11,3.4f), "DauCot" => (12,1.1f),
            "Cay_Kho" => (13,4.4f), "XeHong" => (14,1.95f),
            "Cong_PhongAn" => (_zone==28?10:15,5.5f),
            "LauSay" => (_zone==12?18:16,.88f), "Da_Reu" => (17,1.1f),
            "PhaLe_Lon" => (_zone==34?20:18,2.5f), "Nam" => (19,.78f),
            "HoaDong" => (_zone>=24?20:25,.71f),
            "Da_Nhon" => (_zone is 21 or 28?21:30,1.02f),
            "ThapDa" => (_zone==28?11:22,2.55f),
            "ThungGo" => (23,.96f), "Xuong" => (24,.8f),
            "BuiGai" => (_zone==14?29:25,.88f), "DuongXi" => (26,.83f),
            "ToOng" => (27,1.15f), "DenLong" => (28,2.9f),
            "Da_Chong" => (_zone>=24?29:30,1.25f), "MangDa" => (31,1.65f),
            _ => (-1,0)
        };

        // Cập nhật liên kết hình mà giữ nguyên ID đối tượng, cổng, vùng đi và va chạm.
        public static void BindExisting()
        {
            for(int zone=WorldAtlas.First;zone<=WorldAtlas.Last;zone++)
            {
                string file=$"Assets/_Project/Prefabs/Resources/Atlas/{zone}.prefab";
                using var scope=new PrefabUtility.EditPrefabContentsScope(file);
                new AtlasIllustration(zone).Apply(scope.prefabContentsRoot.transform);
            }
        }
    }
}
