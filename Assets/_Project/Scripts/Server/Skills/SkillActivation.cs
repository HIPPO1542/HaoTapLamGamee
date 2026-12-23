using System;
using MaPhap.Skills;
using MaPhap.Stats;

namespace MaPhap.Server.Skills
{
    public enum CastResult { Blocked, CoolingDown, NotEnoughKi, Started }

    // Thời gian, giá KI và trạng thái do bên chạy trận cung cấp, không đọc từ gói tin client.
    public static class SkillActivation
    {
        public static CastResult TryBegin(CharacterStats actor, SkillCooldown timer, float now,
            bool allowed, long cost, float baseCooldown, int slot, float statusSpeed,
            float buffSpeed, out float cooldown)
        {
            cooldown = 0f;
            if (!allowed || actor.IsDead) return CastResult.Blocked;
            if (!timer.IsReady(now)) return CastResult.CoolingDown;
            if (!actor.TrySpendKi(cost)) return CastResult.NotEnoughKi;

            float speed = Math.Max(0.1f, statusSpeed);
            if (slot <= 2) speed *= buffSpeed;
            cooldown = baseCooldown / speed;
            timer.Trigger(now, cooldown);
            return CastResult.Started;
        }
    }
}
