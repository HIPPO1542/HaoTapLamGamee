using System.Collections;
using System.Linq;
using MaPhap.Enemies;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Map Bìa rừng nhiều tầng: đứng được trên từng tầng, Gấu không rời bục, lối ra hiện tên.</summary>
    public class BiaRungMapTests
    {
        private SkillTestRig _rig;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _rig = new SkillTestRig();
            yield return _rig.Load("Map_BiaRung");
        }

        [UnityTest]
        public IEnumerator EveryLedge_CanBeStoodOn()
        {
            PlatformEffector2D[] ledges = Object.FindObjectsByType<PlatformEffector2D>();
            Assert.AreEqual(8, ledges.Length);
            foreach (PlatformEffector2D ledge in ledges)
            {
                Bounds b = ledge.GetComponent<BoxCollider2D>().bounds;
                yield return _rig.StandAt(b.center.x, b.max.y + 1f);
                yield return new WaitForSeconds(0.8f);
                Assert.IsTrue(_rig.Motor.IsGrounded, ledge.name);
                Assert.AreEqual(b.max.y + 0.75f, _rig.Body.position.y, 0.1f, ledge.name);
            }
        }

        [UnityTest]
        public IEnumerator Jump_FromPlatformToLeftBranch()
        {
            float top = GameObject.Find("Nhanh_Trai").GetComponent<BoxCollider2D>().bounds.max.y;
            yield return _rig.StandAt(-0.8f, 3.95f);
            yield return new WaitForSeconds(0.2f);
            _rig.Input.MoveValue = Vector2.right;
            _rig.Input.Jump = true;
            yield return new WaitForSeconds(0.85f);
            _rig.Input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(top + 0.75f, _rig.Body.position.y, 0.1f);
        }

        [UnityTest]
        public IEnumerator BearsOnLedges_StayOnThem()
        {
            EnemyController[] bears = _rig.Enemies.Where(e => e.Definition.DisplayName == "Gấu Rừng Độc Giáp").ToArray();
            bears = bears.Where(b => b.Home.y > 4f).ToArray();
            Assert.AreEqual(4, bears.Length, "Gấu ở tầng cao");
            foreach (EnemyController bear in bears) bear.Push(30f, 0.2f);
            yield return new WaitForSeconds(0.6f);
            foreach (EnemyController bear in bears)
            {
                Collider2D under = Physics2D.OverlapPointAll(new Vector2(bear.transform.position.x, bear.GetComponent<Collider2D>().bounds.min.y - 0.15f))
                    .FirstOrDefault(c => c.usedByEffector);
                Assert.IsNotNull(under, "Dưới chân Gấu phải còn bục");
            }
        }

        [UnityTest]
        public IEnumerator Exit_ShowsNameOnlyWhenNear()
        {
            MapExit cave = GameObject.Find("Exit_HangSoi").GetComponent<MapExit>();
            Assert.AreEqual(4, Object.FindObjectsByType<MapExit>().Length);
            Assert.IsFalse(cave.LabelVisible);
            yield return _rig.StandAt(cave.transform.position.x);
            yield return null;
            Assert.IsTrue(cave.LabelVisible);
        }
    }
}
