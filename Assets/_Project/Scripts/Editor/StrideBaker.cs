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
            foreach (var (state,count) in new[] {
                (PlayerAnim.Run,16), (PlayerAnim.Fly,8), (PlayerAnim.Hover,8), (PlayerAnim.Idle,12) })
            {
                var source = new Texture2D(2,2);
                try
                {
                    var pose = state==PlayerAnim.Run ? PlayerAnim.Hover : state;
                    source.LoadImage(File.ReadAllBytes($"{folder}/M1_{pose}_0.png"));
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
            foreach(var state in new[]{PlayerAnim.Air,PlayerAnim.Rise,PlayerAnim.Punch,PlayerAnim.Kick,
                PlayerAnim.Finisher,PlayerAnim.Cast,PlayerAnim.Hurt})
            {
                int count=state==PlayerAnim.Air ? 8 : state is PlayerAnim.Rise or PlayerAnim.Hurt ? 6 : 10;
                var source=new Texture2D(2,2);
                try
                {
                    for(int i=0;i<count;i++)
                    {
                        if(i%2==0) source.LoadImage(File.ReadAllBytes($"{folder}/M1_{state}_{i/2}.png"));
                        var canvas=StrideArt.Accent(state,source.GetPixels32(),i,count);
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
