using System.IO;
using MaPhap.Placeholder;
using MaPhap.Player;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Editor
{
    public static partial class BiaRungSceneBuilder
    {
        // Explicit bake only. Rebuilding maps never overwrites hand-drawn frames.
        public static void BakeStride()
        {
            const string folder = "Assets/_Project/Art/Placeholder/M1";
            foreach (var (state,count,pose) in new[] {
                (PlayerAnim.Run,16,1), (PlayerAnim.Fly,8,0), (PlayerAnim.Hover,8,0), (PlayerAnim.Idle,12,0) })
            {
                var source = new Texture2D(2,2);
                try
                {
                    source.LoadImage(File.ReadAllBytes($"{folder}/M1_{state}_{pose}.png"));
                    if (source.width!=96 || source.height!=96) throw new System.InvalidOperationException(state.ToString());
                    var pixels = source.GetPixels32();
                    for(int i=0;i<count;i++)
                    {
                        var canvas = StrideArt.Pose(state,pixels,i,count);
                        File.WriteAllBytes($"{folder}/Smooth_{state}_{i}.png",canvas.EncodeToPNG());
                    }
                }
                finally { Object.DestroyImmediate(source); }
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            EnsurePlayerAnimation();
        }
    }
}
