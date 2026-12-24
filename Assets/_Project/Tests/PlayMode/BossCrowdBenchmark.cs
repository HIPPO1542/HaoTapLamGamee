using System.Collections;
using System.IO;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using NUnit.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Chạy riêng trong PlayMode có GPU. Giới hạn CPU ở tiến trình thử bên ngoài nếu cần.</summary>
    public class BossCrowdBenchmark
    {
        private static readonly int[] Order = {5, 8, 4, 2, 7, 6, 3, 1, 2, 4, 1, 2, 1};

        private sealed class Actor
        {
            internal PlayerMotor2D Motor;
            internal Rigidbody2D Body;
            internal PlayerFocus Focus;
            internal readonly SkillTestRig.TestInput Controls = new();
            internal readonly ActiveSkill[] Slots = new ActiveSkill[9];
            internal float Next, LastX, Travel;
            internal int Cycle, Hits, Casts;

            internal void Bind(PlayerMotor2D motor, Damageable boss)
            {
                Motor = motor;
                Body = motor.GetComponent<Rigidbody2D>();
                Focus = motor.GetComponent<PlayerFocus>();
                motor.SetInput(Controls);
                var stats = motor.GetComponent<CharacterStatsComponent>().Stats;
                boss.HitBy += (who, amount) => { if (who == stats && amount > 0) Hits++; };
                foreach (var skill in motor.GetComponents<ActiveSkill>())
                {
                    int slot = skill.Definition.Slot;
                    motor.GetComponent<SkillUnlocks>().Set(slot, true);
                    Slots[slot] = skill;
                    skill.SetLevel(7);
                }
                // Mô phỏng đủ tải chia buff, không mở khóa tổ đội trong phần chơi thật.
                motor.GetComponent<SupportSkill>().SetParty(1);
            }

            internal bool Step(int index, float t, float bossX, FocusTarget target, bool burst)
            {
                float x = Body.position.x;
                Travel += Mathf.Abs(x - LastX);
                LastX = x;
                float goal = bossX + (index % 2 == 0 ? -1 : 1) * (1.9f + 1.5f * Mathf.Sin(3*t + index*1.5f));
                Controls.MoveValue = Mathf.Abs(goal-x) < 0.12f ? Vector2.zero : goal > x ? Vector2.right : Vector2.left;
                if (t < Next) return false;
                Next += burst ? 0.14f : 0.17f;
                Focus.Focus(target);
                Motor.Face(x < bossX);
                for (int i = 0; i < Order.Length; i++)
                {
                    var skill = Slots[Order[Cycle++ % Order.Length]];
                    if (skill.CooldownRemaining > 0) continue;
                    if (skill is MeleeStrikeSkill melee ? melee.TryStrike() : skill.TryCast())
                    {
                        Casts++;
                        return true;
                    }
                }
                return false;
            }
        }

        [UnityTest, Explicit("Đo riêng trên máy thử có GPU, ghi CSV vào Logs"), Timeout(600000)]
        public IEnumerator TenPlayers() => Run(10);

        [UnityTest, Explicit("Kiểm tra HUD với 12 người cùng đánh trùm"), Timeout(600000)]
        public IEnumerator TwelvePlayers() => Run(12);

        private static IEnumerator Run(int count)
        {
            int sync = QualitySettings.vSyncCount, limit = Application.targetFrameRate;
            var random = Random.state;
            try
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
                var folder = Path.Combine(Application.dataPath, "..", "Logs", "BossCrowd");
                Directory.CreateDirectory(folder);
                using var output = new StreamWriter(Path.Combine(folder, count==10 ? "frames.csv" : "frames12.csv"));
                output.WriteLine("mode,seconds,ms,bytes,casts,hits,visible,draws");
                for (int run = 1; run <= (count==10 ? 3 : 1); run++)
                    foreach (int width in run == 2 ? new[]{1920,1280} : new[]{1280,1920})
                        foreach (bool burst in new[]{true,false})
                            yield return Round(output, run, width, burst, count);
            }
            finally
            {
                QualitySettings.vSyncCount = sync;
                Application.targetFrameRate = limit;
                Random.state = random;
            }
        }

        private static IEnumerator Round(StreamWriter output, int run, int width, bool burst, int count)
        {
            Random.InitState(241);
            yield return SceneManager.LoadSceneAsync("Map_HangSoi");
            yield return null;
            var boss = Object.FindObjectsByType<EnemyController>().Single(e => e.Definition.Rank == EnemyRank.ThuLinh);
            foreach (var gate in Object.FindObjectsByType<World.MapExit>()) gate.enabled = false;
            boss.SetWalkRange(boss.Home.x - 2, boss.Home.x + 2);
            boss.Stats.SetGear(0, 100000000, 0, 0, 0);
            boss.Stats.RestoreAll();
            var target = boss.GetComponent<FocusTarget>();
            var local = Object.FindAnyObjectByType<PlayerMotor2D>();
            var actors = new Actor[count];
            var cam = Camera.main;
            var rt = new RenderTexture(width, width * 9 / 16, 24);
            int renders = 0;
            void Rendered(ScriptableRenderContext context, Camera camera)
            {
                if (camera == cam) renders++;
            }
            RenderPipelineManager.endCameraRendering += Rendered;
            try
            {
                cam.targetTexture = rt;
                cam.aspect = 16f / 9f;
                foreach (var canvas in Object.FindObjectsByType<Canvas>())
                {
                    if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera = cam;
                    canvas.planeDistance = 2;
                }
                for (int i = 0; i < count; i++)
                {
                    var actor = actors[i] = new Actor();
                    actor.Bind(i == 0 ? local : Object.Instantiate(local), boss.GetComponent<Damageable>());
                    for (int j = 0; j < i; j++)
                        Physics2D.IgnoreCollision(actor.Body.GetComponent<Collider2D>(), actors[j].Body.GetComponent<Collider2D>());
                }
                yield return null;
                for (int i = 0; i < count; i++)
                {
                    var actor = actors[i];
                    actor.Motor.GetComponent<PlayerElement>().Set((ElementType)(i % 5));
                    var stats = actor.Motor.GetComponent<CharacterStatsComponent>().Stats;
                    stats.SetGear(0, 500000, 200, 5000000, 0);
                    stats.RestoreAll();
                    actor.Body.position = boss.Home + new Vector2((i % 2 == 0 ? -1 : 1) * (1 + i*0.28f), 0.25f);
                    actor.Next = burst ? 0 : i * 0.037f;
                }
                yield return new WaitForSecondsRealtime(0.75f);
                foreach (var actor in actors) actor.LastX = actor.Body.position.x;
                var frames = new (double seconds, double ms, long bytes, int casts, int hits, int visible, long draws)[40000];
                using var draw = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
                using var alloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
                int n = 0, lastHits = 0;
                renders = 0;
                double start = Time.realtimeSinceStartupAsDouble, previous = start;
                while (previous - start < 12 && n < frames.Length)
                {
                    int visible = 0, casts = 0;
                    for (int i = 0; i < count; i++)
                    {
                        var point = cam.WorldToViewportPoint(actors[i].Body.transform.position);
                        if (point.x >= 0 && point.x <= 1 && point.y >= 0 && point.y <= 1) visible++;
                        if (actors[i].Step(i, (float)(previous-start), boss.transform.position.x, target, burst)) casts++;
                    }
                    yield return null;
                    double now = Time.realtimeSinceStartupAsDouble;
                    int hits = 0;
                    foreach (var actor in actors) hits += actor.Hits;
                    frames[n++] = (now-start, (now-previous)*1000, alloc.Valid ? alloc.LastValue : -1,
                        casts, hits-lastHits, visible, draw.Valid ? draw.LastValue : -1);
                    previous = now;
                    lastHits = hits;
                }
                string mode = width + (burst ? "_burst" : "_raid") + run;
                for (int i = 0; i < n; i++)
                {
                    var f = frames[i];
                    output.WriteLine(System.FormattableString.Invariant(
                        $"{mode},{f.seconds:F4},{f.ms:F4},{f.bytes},{f.casts},{f.hits},{f.visible},{f.draws}"));
                }
                output.Flush();
                Assert.IsTrue(renders >= n-2 && boss.Stats.Hp > 0);
                Assert.IsTrue(actors.All(a => a.Travel > 1 && a.Casts > 0 && a.Hits > 0));
            }
            finally
            {
                RenderPipelineManager.endCameraRendering -= Rendered;
                if (cam) cam.targetTexture = null;
                rt.Release();
                Object.Destroy(rt);
            }
        }
    }
}
