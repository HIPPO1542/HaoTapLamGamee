using UnityEngine;

namespace MaPhap.World
{
    /// <summary>
    /// Lò xo tắt dần tới hạn, giải chính xác cho đích đi đều trong khung hình. Khác Mathf.SmoothDamp, khoảng trễ không đổi
    /// khi khung hình dài ngắn khác nhau, nên nhân vật đang chạy đều không bị rung trên màn hình.
    /// </summary>
    public static class SmoothFollow
    {
        public static float Step(float x, ref float velocity, float targetBefore, float targetNow, float smoothTime, float dt)
        {
            if (dt <= 0f) return x;
            if (smoothTime <= 0f)
            {
                velocity = 0f;
                return targetNow;
            }
            float w = 2f / smoothTime, speed = (targetNow - targetBefore) / dt, lag = 2f * speed / w;
            float y = x - targetBefore + lag, v = velocity - speed, k = v + w * y, decay = Mathf.Exp(-w * dt);
            velocity = speed + (k - w * (y + k * dt)) * decay;
            return targetNow - lag + (y + k * dt) * decay;
        }
    }
}
