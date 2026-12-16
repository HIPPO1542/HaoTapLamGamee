using System.Collections;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Enemies;
using MaPhap.Player;
using MaPhap.Stats;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Quái đuổi theo người đi bộ không được đi một bước dừng một bước hay lật mặt liên tục.</summary>
    public class SmoothMotionPlayTests
    {
        [UnityTest]
        public IEnumerator ChasingWolf_DoesNotStutter()
        {
            yield return TestArena.Load();
            var motor = Object.FindAnyObjectByType<PlayerMotor2D>();
            var body = motor.GetComponent<Rigidbody2D>();
            CharacterStats me = motor.GetComponent<CharacterStatsComponent>().Stats;
            EnemyController wolf = Object.FindObjectsByType<EnemyController>()
                .Where(e => e.Definition.DisplayName.StartsWith("Sói")).OrderBy(e => e.Home.x).First();
            var wolfBody = wolf.GetComponent<Rigidbody2D>();
            var visual = wolf.GetComponentInChildren<SpriteRenderer>();
            body.position = (Vector2)wolf.transform.position + new Vector2(3f, 0.3f);
            yield return new WaitForFixedUpdate();
            wolf.GetComponent<Damageable>().ReceiveHit(1, false, 0, me);
            motor.AutoMove = new Vector2(0.35f, 0f); // đi chậm hơn quái để quái luôn ở quanh mép tầm đánh

            int starts = 0, flips = 0;
            bool moving = false, flipped = visual.flipX;
            float biggestJump = 0f, last = wolfBody.linearVelocity.x;
            for (int i = 0; i < 150; i++)
            {
                yield return new WaitForFixedUpdate();
                float v = wolfBody.linearVelocity.x;
                biggestJump = Mathf.Max(biggestJump, Mathf.Abs(v - last));
                last = v;
                bool now = Mathf.Abs(v) > 0.1f;
                if (now && !moving) starts++;
                moving = now;
                if (visual.flipX != flipped) flips++;
                flipped = visual.flipX;
            }
            Assert.GreaterOrEqual(starts, 1, "quái phải đuổi");
            Assert.LessOrEqual(starts, 6, "quái đi rồi dừng quá nhiều lần trong 3 giây");
            Assert.LessOrEqual(flips, 1);
            Assert.Less(biggestJump, 1.2f, "tốc độ đổi đột ngột");
        }
    }
}
