using System.IO;
using System.Linq;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MaPhap.Editor
{
    /// <summary>Dựng các tư thế rời cho bộ hình tạm. Chỉ chạy khi thay nguồn, không xử lý pixel lúc chơi.</summary>
    public static class NpcPoseBaker
    {
        private const int W = NpcPoseBook.Width, H = NpcPoseBook.Height;
        private const string Output = "Assets/_Project/Art/Placeholder/NguThon/NpcPoses.png";
        private const string Book = "Assets/_Project/Data/Resources/NpcPoses.asset";

        [MenuItem("MaPhap/Dựng khung đứng NPC")]
        public static void Bake()
        {
            var settings = AssetDatabase.LoadAssetAtPath<OriginSettings>("Assets/_Project/Data/OriginSettings.asset");
            var sources = new Sprite[14];
            for (int i=0;i<5;i++)
            {
                var village = settings.Village((ElementType)i);
                sources[i] = village.elder;
                sources[i+5] = village.mentor;
            }
            var scene = EditorSceneManager.OpenPreviewScene(BiaRungSceneBuilder.Cum1SceneDir + "/Map_Lang.unity");
            try
            {
                var map = scene.GetRootGameObjects().Select(root=>root.GetComponent<MapInfo>()).First(m=>m!=null);
                Sprite Npc(string id) => map.transform.Find("Canh/NPC_"+id).GetComponent<SpriteRenderer>().sprite;
                sources[10] = Npc("Thợ Rèn");
                sources[11] = Npc("Shop");
                sources[12] = Npc("Thương Hội");
                sources[13] = settings.Elder;
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }

            var atlas = new Texture2D(W*NpcPoseBook.Poses,H*sources.Length,TextureFormat.RGBA32,false);
            for (int row=0;row<sources.Length;row++)
            {
                var source = RestPose(sources[row]);
                var eyes = ClosedEyes(source,row);
                for (int pose=0;pose<NpcPoseBook.Poses;pose++)
                    atlas.SetPixels32(pose*W,(sources.Length-1-row)*H,W,H,
                        Animate(pose==9 ? eyes : source,row,pose));
            }
            File.WriteAllBytes(Output,atlas.EncodeToPNG());
            Object.DestroyImmediate(atlas);
            AssetDatabase.ImportAsset(Output,ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(Output);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 32;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = FilterMode.Point;
            var options = new TextureImporterSettings();
            importer.ReadTextureSettings(options);
            options.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(options);
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            var book = AssetDatabase.LoadAssetAtPath<NpcPoseBook>(Book);
            if (!book)
            {
                book = ScriptableObject.CreateInstance<NpcPoseBook>();
                AssetDatabase.CreateAsset(book,Book);
            }
            book.SetFrames(AssetDatabase.LoadAssetAtPath<Sprite>(Output),sources);
            EditorUtility.SetDirty(book);
            AssetDatabase.SaveAssetIfDirty(book);
            Debug.Log($"Đã dựng {sources.Length} hàng NPC, mỗi hàng {NpcPoseBook.Poses} tư thế.");
        }

        // Tọa độ khớp tính từ đỉnh ô. Toàn bộ tư thế dùng cùng tỷ lệ và vạch chân.
        private static Color32[] RestPose(Sprite sprite)
        {
            Rect rect = sprite.rect;
            var texture = new Texture2D(2,2);
            texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(sprite)));
            var original = texture.GetPixels32();
            var output = new Color32[W*H];
            float step = rect.height/H;
            for (int y=0;y<H;y++)
            for (int x=0;x<W;x++)
            {
                int sx = Mathf.FloorToInt(rect.center.x+(x+0.5f-W*0.5f)*step);
                if (sx<rect.xMin || sx>=rect.xMax) continue;
                int sy = Mathf.FloorToInt(rect.yMax-(y+0.5f)*step);
                output[y*W+x] = original[sy*texture.width+sx];
            }
            Object.DestroyImmediate(texture);
            return output;
        }

        private static Color32[] ClosedEyes(Color32[] rest,int row)
        {
            // Các cụ đã nheo mắt giữ nguyên nụ cười. Tâm hai mắt phụ thuộc góc nhìn từng NPC.
            var frame = (Color32[])rest.Clone();
            void Blink(int x,int y,int radius)
            {
                var skin = row is 0 or 4 or 8 or 9 ? new Color32(238,152,97,255) : new Color32(255,196,148,255);
                var lash = new Color32(58,31,33,255);
                for (int dx=-radius;dx<=radius;dx++)
                for (int dy=-2;dy<=3;dy++)
                {
                    bool edge = Mathf.Abs(dx)==radius;
                    if (edge && dy>2) continue;
                    frame[(y+dy)*W+x+dx] = dy==(edge ? 0 : 1) || dy==0 && !edge && radius>3 ? lash : skin;
                }
            }
            switch (row)
            {
                case 0: Blink(64,38,3); Blink(78,38,4); break;
                case 3: Blink(46,39,3); Blink(60,39,4); break;
                case 4: Blink(46,34,3); Blink(60,34,4); break;
                case 5: Blink(55,40,3); Blink(69,39,4); break;
                case 6: Blink(53,43,3); Blink(67,43,5); break;
                case 7: Blink(48,42,3); Blink(62,41,4); break;
                case 8: Blink(44,39,3); Blink(56,37,4); break;
                case 9: Blink(46,34,3); Blink(59,33,4); break;
            }
            return frame;
        }

        private static readonly int[] Body = {0,1,1,2,2,3,4,4,3,3};
        private static readonly int[] Nod = {0,0,1,1,2,2,3,4,4,5};
        private static readonly int[] Hand = {0,0,1,2,3,3,4,6,7,8};
        private static readonly int[] Neck = {51,56,51,56,51,51,55,55,51,50,44,47,44,51};
        private static readonly int[] Hem = {112,115,102,112,111,116,115,116,112,114,100,112,101,114};

        private static Color32[] Animate(Color32[] source,int row,int pose)
        {
            var output = new Color32[W*H];
            int hip = Body[pose], nod = Nod[pose], neck = Neck[row];
            float hand = Hand[pose];
            float degree = (row>=10 ? 0.65f : -0.57f)*nod;

            // Ghép từng phần quanh khớp. Các bước quay chỉ đổi góc và vị trí.
            for (int y=0;y<H;y++)
            for (int x=0;x<W;x++)
            {
                int index = (H-y-1)*W+x;
                if (y>=119) { output[index]=source[y*W+x]; continue; }
                Color32 Sample(int sx,int sy) => (uint)sx<W && (uint)sy<H ? source[sy*W+sx] : default;
                Color32 Pivot(int cx,int cy,float degrees,int lift)
                {
                    float rad = -degrees*Mathf.Deg2Rad;
                    int px = x-cx, py = y-cy-lift;
                    int sx = cx+Mathf.RoundToInt(px*Mathf.Cos(rad)-py*Mathf.Sin(rad));
                    int sy = cy+Mathf.RoundToInt(px*Mathf.Sin(rad)+py*Mathf.Cos(rad));
                    return Sample(sx,sy);
                }

                // Chân trụ giữ nguyên, chân còn lại gập ở đầu gối dưới gấu áo.
                int knee = y>=Hem[row] && y<115 && x<72 && row!=1 ? hip/2 : 0;
                var pixel = Sample(x+knee,y);
                if (y < Hem[row]+hip)
                {
                    // Hông hạ xuống, vai chuyển trước khuỷu tay một nhịp.
                    pixel = Sample(x,y-hip);
                    if (y<neck+hip)
                    {
                        var head = Pivot(70,neck,degree,hip+nod/3);
                        if (y<neck-4 || head.a>100) pixel=head;
                    }
                    else if (y<99 && (x<49 || x>91))
                    {
                        bool right = x>91;
                        float arm = hand * (right ? 0.51f : -0.36f);
                        var sleeve = Pivot(right ? 92 : 49,neck+5,arm,hip);
                        if (sleeve.a>64 || x<38 || x>103) pixel=sleeve;
                    }
                }
                // Búa xoay quanh bàn tay, gậy tì đất không nhấc theo người.
                if (row==10 && x>=85 && y>=12 && y<80)
                {
                    var hammer = Pivot(101,61,-hand*0.8f,hip/2);
                    if (hammer.a>70 || x>95) pixel=hammer;
                }
                if ((row==1 && x<45 && y>60) || (row==13 && x>90)) pixel=Sample(x,y);
                output[index] = pixel;
            }
            return output;
        }
    }
}
