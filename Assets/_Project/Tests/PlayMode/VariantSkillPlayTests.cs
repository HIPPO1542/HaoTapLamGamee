using System.Collections;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Ô 6 và 7: chiêu của 4 hệ Dị Biến.</summary>
    public class VariantSkillPlayTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();
        private VariantAttackSkill _attack;
        private VariantControlSkill _control;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return _rig.Load();
            _attack = _rig.Skill<VariantAttackSkill>();
            _control = _rig.Skill<VariantControlSkill>();
        }

        [UnityTest]
        public IEnumerator TrieuHoan_ChangesFormAndBitesAtMilestones([Values(1, 3, 5, 7)] int level)
        {
            Use(VariantType.TrieuHoan);
            _rig.Me.SetCapTier(2);
            _rig.Me.ResetBase(new MaPhap.Stats.StatSettings { BaseHp = 20000, BaseKi = 500000, BaseCongLuc = 10 });
            Assert.AreEqual(level, _attack.SetLevel(level));
            yield return _rig.StandAt(2f);
            Assert.IsTrue(_attack.TryCast());
            var pet = _attack.Pet;
            var visual = pet.GetComponent<SpriteRenderer>();
            Assert.AreEqual(.4f, pet.GetComponent<CircleCollider2D>().radius);
            string prefix = $"HoLy_{(level-1)/2}_";
            StringAssert.StartsWith(prefix, visual.sprite.name);
            float until = Time.time + 2.5f;
            while (_rig.Hits.Count == 0 && Time.time < until) yield return null;
            Assert.Greater(_rig.Hits.Count, 0);
            Assert.That(visual.sprite.name, Does.Match(prefix + "(8|9|10|11)$"));
        }

        [UnityTest]
        public IEnumerator FullRoster_ExcludesWind_AndMapsAll45Coefficients()
        {
            var actor = _rig.Motor;
            var variants = actor.GetComponent<PlayerVariant>();
            var domains = actor.GetComponent<PlayerDomain>();
            Assert.AreEqual(3, variants.Choices.Count);
            int count = 0;
            foreach (var element in _rig.Element.Elements)
            {
                _rig.Element.Set(element.Type);
                foreach (var v in variants.Choices)
                {
                    Use(v.Type);
                    for (int i = 0; i < domains.Choices.Count; i++)
                    {
                        domains.Select(i);
                        Assert.AreEqual(v.Factor(element.Type, domains.Current.Type), variants.Factor());
                        count++;
                    }
                }
            }
            Assert.AreEqual(45, count);
            actor.GetComponent<SkillUnlocks>().Set(8, false);
            Assert.AreEqual(1f, variants.Factor());
            yield return null;
        }

        [UnityTest]
        public IEnumerator Pet_StrikesWhileOwnerIsStunned_AndCreditsOwner()
        {
            Use(VariantType.TrieuHoan);
            yield return _rig.StandAt(2f);
            var dummy = SkillTestRig.Dummy;
            MaPhap.Stats.CharacterStats credit = null;
            dummy.HitBy += (attacker, _) => credit = attacker;
            Assert.IsTrue(_attack.TryCast());
            Assert.IsTrue(_rig.MyStatus.ApplyStun(3f, 0f));
            yield return new WaitForSeconds(1.4f);
            Assert.IsFalse(_rig.MyStatus.CanAct);
            Assert.AreSame(_rig.Me, credit);
            Assert.AreEqual(_rig.Expected(65f * 1.4f), _rig.Hits.First().result.Dealt, 1);
        }

        private void Use(VariantType t)
        {
            var variants = _rig.Motor.GetComponent<PlayerVariant>();
            variants.Select(variants.Choices.ToList().FindIndex(v => v.Type == t));
            Assert.AreEqual(t, variants.Current.Type);
        }

        /// <summary>Đặt quái đứng yên ở các vị trí cho trước (tắt AI).</summary>
        private void PlaceWolves(params float[] xs)
        {
            for (int i = 0; i < xs.Length; i++)
            {
                EnemyController e = _rig.Enemies[i];
                e.enabled = false;
                e.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                e.transform.position = new Vector3(xs[i], e.transform.position.y, 0f);
                e.Stats.ResetBase(new MaPhap.Stats.StatSettings { BaseHp = 100_000 });
            }
            Physics2D.SyncTransforms();
        }

        [UnityTest]
        public IEnumerator LockedChain_DoesNotAcquireLateTargets()
        {
            Use(VariantType.Loi);
            yield return _rig.StandAt(11f);
            PlaceWolves(14f, 17f, 25f, 31f);
            Assert.IsTrue(_rig.Motor.GetComponent<MaPhap.Player.PlayerFocus>().Focus(_rig.Enemies[0].GetComponent<FocusTarget>()));
            Assert.IsTrue(_attack.TryCast());
            PlaceWolves(14f, 22f, 16f, 31f);
            yield return new WaitForSeconds(0.8f);
            CollectionAssert.AreEqual(new[] { _rig.Enemies[0].gameObject, _rig.Enemies[1].gameObject },
                _rig.Hits.Select(h => h.target.gameObject).ToArray());
        }


        [UnityTest]
        public IEnumerator Loi_BouncesThreeTimes_Costs20PercentMoreKi()
        {
            Use(VariantType.Loi);
            yield return _rig.StandAt(11f);
            PlaceWolves(14f, 17f, 20f, 23f);
            long max = _rig.Me.MaxKi, ki = _rig.Me.Ki;
            _rig.Input.Slot = 6;
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(System.Math.Round(System.Math.Round(max * 0.04) * 1.2), ki - _rig.Me.Ki, 1);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 },
                _rig.Hits.Select(h => System.Array.FindIndex(_rig.Enemies, e => e.Stats == h.target.Stats)).ToArray(), "Nảy lần lượt sang con gần nhất");
            float[] percents = { 280f, 224f, 179.2f, 143.36f };
            for (int i = 0; i < 4; i++) Assert.AreEqual(_rig.Expected(percents[i]), _rig.Hits[i].result.Dealt, 2);
        }

        [UnityTest]
        public IEnumerator NoTarget_DoesNotSpendKi()
        {
            Use(VariantType.Loi);
            yield return _rig.StandAt(-9f);
            long ki = _rig.Me.Ki;
            Assert.IsFalse(_attack.TryCast());
            Assert.IsFalse(_control.TryCast());
            Use(VariantType.TrieuHoan);
            Assert.IsFalse(_control.TryCast(), "Chưa có linh thú thì không giam được");
            Assert.AreEqual(ki, _rig.Me.Ki);
            Assert.AreEqual(0f, _attack.CooldownRemaining);
        }


        [UnityTest]
        public IEnumerator AmAnh_OneHit_ReducesHealing()
        {
            Use(VariantType.AmAnh);
            yield return _rig.StandAt(0f);
            Assert.IsTrue(_attack.TryCast());
            Damageable dummy = SkillTestRig.Dummy;
            yield return null;
            Assert.AreEqual(30, dummy.Stats.HealReductionPercent);
            yield return new WaitForSeconds(4.3f);
            Assert.AreEqual(1, _rig.Hits.Count);
            Assert.AreEqual(_rig.Expected(220f), _rig.Hits[0].result.Dealt, 1);
            Assert.AreEqual(0, dummy.Stats.HealReductionPercent);
        }

        [UnityTest]
        public IEnumerator TrieuHoan_PetFights_SharesDamage_CooldownStartsAfterItLeaves()
        {
            Use(VariantType.TrieuHoan);
            yield return _rig.StandAt(2f);
            Assert.IsTrue(_attack.TryCast());
            SpiritPet pet = _attack.Pet;
            Assert.AreEqual(_rig.Me.MaxHp * 35 / 100, pet.Body.Stats.MaxHp);
            long hp = _rig.Me.Hp;
            _rig.MyBody.ReceiveHit(20, false, 100);
            Assert.AreEqual(19, hp - _rig.Me.Hp);
            Assert.AreEqual(1, pet.Body.Stats.MaxHp - pet.Body.Stats.Hp, "Linh thú chịu thay 6%");
            yield return new WaitForSeconds(5f);
            Assert.That(_rig.Hits.Count, Is.InRange(5, 6), "Mỗi 0,8 giây một đòn");
            Assert.AreEqual(_rig.Expected(65f), _rig.Hits[0].result.Dealt, 1);
            Assert.Greater(_attack.CooldownRemaining, 14f, "Chưa đếm hồi chiêu khi linh thú còn");
            pet.Body.Stats.TakeDamage(1_000_000, 100);
            yield return null;
            yield return null;
            Assert.IsTrue(_attack.Pet == null);
            Assert.AreEqual(12f, _attack.CooldownRemaining, 0.2f);
            Assert.AreEqual(0, _rig.Me.DamageTakenPercent);
        }

        [UnityTest]
        public IEnumerator Loi_ConsumesMarksAndRejectsEmptyCast()
        {
            Use(VariantType.Loi);
            yield return _rig.StandAt(0f);
            var variant = _rig.Motor.GetComponent<PlayerVariant>();
            Assert.IsFalse(variant.Choices.Any(x => x.Type == VariantType.Phong));
            Assert.IsFalse(_control.TryCast());
            Assert.IsTrue(_attack.TryCast());
            Assert.AreEqual(2, variant.Marks);
            _rig.Me.RestoreAll();
            Assert.IsTrue(_control.TryCast());
            Assert.AreEqual(0, variant.Marks);
            Assert.AreEqual(_rig.Expected(440f), _rig.Hits.Last().result.Dealt, 2);
        }


        [UnityTest]
        public IEnumerator AmAnh_RootedEnemyCannotMoveButCanAttack()
        {
            Use(VariantType.AmAnh);
            EnemyController wolf = _rig.Enemies[0];
            yield return _rig.StandAt(wolf.transform.position.x - 4f);
            Assert.IsTrue(_attack.TryCast());
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            float x = wolf.transform.position.x;
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual(x, wolf.transform.position.x, 0.02f, "Bị trói chân");
            Assert.IsTrue(wolf.GetComponent<StatusEffects>().CanAct);
            yield return new WaitForSeconds(1f);
            Assert.Less(wolf.transform.position.x, x - 0.5f, "Hết trói thì đuổi tiếp");
        }

        [UnityTest]
        public IEnumerator TrieuHoan_GuardsOwner()
        {
            Use(VariantType.TrieuHoan);
            EnemyController wolf = _rig.Enemies[0];
            wolf.Stats.ResetBase(new MaPhap.Stats.StatSettings { BaseHp = 100_000 });
            yield return _rig.StandAt(wolf.transform.position.x - 1.5f); // xa cọc tập để linh thú chọn Sói
            Assert.IsTrue(_attack.TryCast());
            while (Vector2.Distance(_attack.Pet.transform.position, wolf.transform.position) > 1.2f) yield return null;
            _rig.Me.RestoreAll();
            int before = _rig.Me.DamageTakenPercent;
            Assert.IsTrue(_control.TryCast());
            Assert.AreEqual(before - 6, _rig.Me.DamageTakenPercent);
        }

        [UnityTest]
        public IEnumerator SuperEnemy_ImmuneToParalyzeRootAndCage()
        {
            EnemyController wolf = _rig.Enemies[0];
            wolf.Spawn(true);
            var status = wolf.GetComponent<StatusEffects>();
            Assert.IsFalse(status.ApplyParalyze(1f, 30, 3f));
            Assert.IsFalse(status.ApplyRoot(1f));
            yield return null;
            Assert.AreEqual(1f, status.MoveSpeedMultiplier);
        }
    }
}
