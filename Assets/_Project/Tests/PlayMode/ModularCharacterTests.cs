using System.Collections;
using MaPhap.Player;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    public sealed class ModularCharacterTests
    {
        [UnityTest]
        public IEnumerator CostumeOverridesInventoryAndRestoresLatestGear()
        {
            var rig = new SkillTestRig();
            yield return rig.Load();
            if (!rig.Motor.TryGetComponent<CharacterEquipment>(out var equipment))
                equipment = rig.Motor.gameObject.AddComponent<CharacterEquipment>();
            var profile = new MaPhap.Core.OriginProfile { Element = MaPhap.Elements.ElementType.Moc };
            profile.Inventory.Worn[0] = true;
            equipment.SyncInventory(profile);
            Assert.AreEqual(200, equipment.PartId(PartSlot.body));
            Assert.IsTrue(equipment.TryEquip(101));
            Assert.AreEqual(201, equipment.PartId(PartSlot.body));
            profile.Inventory.Worn[1] = true;
            equipment.SyncInventory(profile);
            Assert.AreEqual(201, equipment.PartId(PartSlot.body));
            equipment.Unequip(PartSlot.body);
            Assert.AreEqual(200, equipment.PartId(PartSlot.body));
            Assert.AreEqual(300, equipment.PartId(PartSlot.leg));
            equipment.enabled = false;
            Assert.IsFalse(rig.MyBody.Visual.forceRenderingOff);
            equipment.enabled = true;
            Assert.IsTrue(rig.MyBody.Visual.forceRenderingOff);
        }

        [Test]
        public void EveryCropLoadsWithPixelSettingsAndSharedCache()
        {
            var list = JsonUtility.FromJson<PartList>(Resources.Load<TextAsset>("data/parts").text);
            var catalog = CharacterCatalog.Shared;
            foreach (var part in list.parts)
                foreach (var frame in part.pi)
                {
                    var sprite = catalog.SpriteFor(frame.id);
                    Assert.AreSame(sprite, catalog.SpriteFor(frame.id));
                    Assert.AreEqual(FilterMode.Point, sprite.texture.filterMode);
                    Assert.AreEqual(32f, sprite.pixelsPerUnit);
                    Assert.AreEqual(1, sprite.texture.mipmapCount);
                }
            foreach (CharPose pose in System.Enum.GetValues(typeof(CharPose)))
                Assert.NotNull(CharPoseController.Sample(pose, .12f));
        }

        [UnityTest]
        public IEnumerator FlipAndChangeCostumeDuringStrike()
        {
            var rig = new SkillTestRig();
            yield return rig.Load();
            foreach (var enemy in rig.Enemies) enemy.enabled = false;
            yield return rig.StandAt(2.85f);
            var source = rig.MyBody.Visual;
            if (!rig.Motor.TryGetComponent<CharacterEquipment>(out var equipment))
                equipment = rig.Motor.gameObject.AddComponent<CharacterEquipment>();
            Assert.IsTrue(equipment.TryEquip(0));
            Assert.IsTrue(equipment.TryEquip(104));
            Assert.IsTrue(source.forceRenderingOff);
            var root = source.transform.Find("CharacterParts");
            var head = root.Find("head").GetComponent<SpriteRenderer>();
            var charm = root.Find("weapon").GetComponent<SpriteRenderer>();
            Assert.IsTrue(charm.enabled);
            int order = -1;
            foreach (string name in new[] { "leg", "body", "head", "hair", "weapon" })
                Assert.AreEqual(++order, root.Find(name).GetComponent<SpriteRenderer>().sortingOrder);
            float x = head.transform.localPosition.x;
            Assert.AreNotEqual(0, x);
            source.flipX = !source.flipX;
            Assert.IsTrue(equipment.TryEquip(100));
            Assert.AreEqual(-x, head.transform.localPosition.x);
            Assert.AreEqual(source.flipX, head.flipX);
            Assert.IsTrue(rig.Skill<MeleeStrikeSkill>().TryStrike());
            Assert.IsTrue(equipment.TryEquip(102));
            var frame = equipment.CurrentFrame;
            var state = equipment.CurrentPose;
            Assert.IsFalse(charm.enabled);
            Assert.IsTrue(equipment.TryEquip(105));
            Assert.AreSame(frame, equipment.CurrentFrame);
            Assert.AreEqual(0, equipment.PartId(PartSlot.weapon));
            Assert.AreEqual(401, equipment.PartId(PartSlot.hair));
            Assert.AreEqual(201, equipment.PartId(PartSlot.body));
            Assert.IsFalse(equipment.TryEquip(-1));
            equipment.UnequipCostume();
            Assert.AreEqual(501, equipment.PartId(PartSlot.weapon));
            Assert.AreEqual(400, equipment.PartId(PartSlot.hair));
            var oldHair = root.Find("hair").GetComponent<SpriteRenderer>().sprite;
            Assert.IsTrue(equipment.TryEquip(103));
            Assert.AreNotSame(oldHair, root.Find("hair").GetComponent<SpriteRenderer>().sprite);
            Assert.IsFalse(equipment.TryEquip(-1));
            Assert.AreSame(frame, equipment.CurrentFrame);
            Assert.AreEqual(state, equipment.CurrentPose);
            Assert.IsTrue(rig.Motor.GetComponent<PlayerAnimator>().Acting);
            foreach (PartSlot slot in System.Enum.GetValues(typeof(PartSlot))) equipment.Unequip(slot);
            Assert.IsFalse(source.forceRenderingOff);
            Assert.IsFalse(root.gameObject.activeSelf);
        }
    }
}
