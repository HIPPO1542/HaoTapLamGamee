using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Input;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MaPhap.Tests
{
    /// <summary>Đồ dùng chung cho test ô 3–8: scene Bìa rừng, input giả, ngẫu nhiên cố định.</summary>
    public class SkillTestRig
    {
        public class TestInput : IPlayerInput
        {
            public Vector2 MoveValue;
            public bool Jump;
            public bool HoldAltitude { get; set; }
            public int Slot;
            public Vector2 Move => MoveValue;
            public bool ConsumeJump() { bool v = Jump; Jump = false; return v; }
            public bool ConsumeAttack() => false;
            public bool ConsumeSkill(int slot)
            {
                if (Slot != slot) return false;
                Slot = 0;
                return true;
            }
        }

        /// <summary>Luôn ra 0,5: đúng giữa ±10%, không chí mạng, không ra hiệu ứng hệ.</summary>
        public class HalfRandom : System.Random
        {
            public override double NextDouble() => 0.5;
        }

        public TestInput Input;
        public Rigidbody2D Body;
        public PlayerMotor2D Motor;
        public PlayerElement Element;
        public CharacterStats Me;
        public Damageable MyBody;
        public StatusEffects MyStatus;
        /// <summary>Quái dưới đất trước, rồi tới tầng cao, mỗi nhóm từ trái sang phải; đã tắt AI đi tuần bằng cách đứng yên tại chỗ ở.</summary>
        public EnemyController[] Enemies;
        public readonly List<(Damageable target, SkillHitResult result)> Hits = new List<(Damageable, SkillHitResult)>();

        /// <param name="map">Trống = phòng thử phẳng.</param>
        public IEnumerator Load(string map = null)
        {
            Hits.Clear();
            yield return map == null ? TestArena.Load() : SceneManager.LoadSceneAsync(map, LoadSceneMode.Single);
            Motor = Object.FindAnyObjectByType<PlayerMotor2D>();
            Body = Motor.GetComponent<Rigidbody2D>();
            Element = Motor.GetComponent<PlayerElement>();
            Me = Motor.GetComponent<CharacterStatsComponent>().Stats;
            MyBody = Motor.GetComponent<Damageable>();
            MyStatus = Motor.GetComponent<StatusEffects>();
            Input = new TestInput();
            Motor.SetInput(Input);
            foreach (ActiveSkill s in Motor.GetComponents<ActiveSkill>())
            {
                s.SetRandom(new HalfRandom());
                s.Hit += (t, r) => Hits.Add((t, r));
            }
            Enemies = Object.FindObjectsByType<EnemyController>().OrderBy(e => e.Home.y > 3f).ThenBy(e => e.Home.x).ToArray();
            yield return new WaitForSeconds(0.8f);
        }

        public T Skill<T>() where T : ActiveSkill => Motor.GetComponent<T>();

        public IEnumerator StandAt(float x, float y = 0.75f)
        {
            Body.position = new Vector2(x, y);
            Body.linearVelocity = Vector2.zero;
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            yield return null;
        }

        public static Damageable Dummy => GameObject.Find("CocTap").GetComponent<Damageable>(); // x = 4

        public long Expected(float percent) =>
            (long)System.Math.Round(Me.CongLuc * percent * Motor.GetComponent<PlayerVariant>().Factor() / 100.0 * (100 + Me.Bonus.DamagePercent) / 100.0);
    }
}
