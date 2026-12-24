using UnityEngine;

namespace MaPhap.Core
{
    /// <summary>Giữ nhịp khung hình đều theo màn hình. Không giới hạn thì lúc nhanh lúc chậm, nhìn như bị giật.</summary>
    public static class FramePacing
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Apply()
        {
            if (Application.isBatchMode) return; // test tự động chạy hết tốc độ
            QualitySettings.vSyncCount = 1;
            // Trong Editor, khung Game không theo VSync nên giới hạn thêm bằng tần số màn hình.
            Application.targetFrameRate = Mathf.Max(60, Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value));
        }
    }
}
