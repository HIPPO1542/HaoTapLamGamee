using System.IO;
using MaPhap.Placeholder;
using MaPhap.Player;
using UnityEditor;

namespace MaPhap.Editor
{
    public static partial class BiaRungSceneBuilder
    {
        // Chỉ dựng hình tạm khi chủ động gọi lệnh này. Giữ nguyên bộ M1 nguồn.
        [MenuItem("MaPhap/Dựng bộ chuyển động M1 Ngọc Vân")]
        public static void BakeStride()
        {
            const string folder = "Assets/_Project/Art/Placeholder/M1";
            foreach (PlayerAnim state in System.Enum.GetValues(typeof(PlayerAnim)))
            {
                int count = state switch
                {
                    PlayerAnim.Run => 16,
                    PlayerAnim.Idle => 12,
                    PlayerAnim.Rise or PlayerAnim.Hurt => 6,
                    PlayerAnim.Fly or PlayerAnim.Air or PlayerAnim.Hover => 8,
                    _ => 10
                };
                for (int i = 0; i < count; i++)
                {
                    var frame = StrideArt.Pose(state, i, count);
                    File.WriteAllBytes($"{folder}/Smooth_{state}_{i}.png", frame.EncodeToPNG());
                }
            }
            File.WriteAllBytes($"{folder}/M1_Portrait.png", StrideArt.Portrait().EncodeToPNG());
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            EnsurePlayerAnimation();
        }
    }
}
