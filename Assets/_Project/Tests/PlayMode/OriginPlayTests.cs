using System.Collections;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.UI;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    public class OriginPlayTests
    {
        private static void Move(OriginJourney j, float x, float y)
        {
            j.transform.position = new Vector3(x,y,0);
            j.GetComponent<Rigidbody2D>().position = j.transform.position;
            Physics2D.SyncTransforms();
        }

        private static IEnumerator Travel(OriginJourney j, string scene)
        {
            Assert.IsTrue(MapTravel.Go(j.GetComponent<PlayerMotor2D>(),scene));
            float until = Time.realtimeSinceStartup + 15;
            while (MapTravel.Busy && Time.realtimeSinceStartup < until) yield return null;
            Assert.AreEqual(scene,j.Here);
            yield return null;
        }

        [UnityTest]
        public IEnumerator EveryVillageHasItsOwnLandmarkAndPracticePosts()
        {
            for (int i=0;i<5;i++)
            {
                yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
                yield return null;
                var screen = Object.FindAnyObjectByType<OriginScreen>();
                var type = (ElementType)i;
                var clip = screen.Settings.Landmark(type);
                Assert.AreEqual(type,screen.Settings.Element(type).Type);
                Assert.AreEqual(FilterMode.Point,clip.sheet.texture.filterMode);
                Assert.AreEqual(32,clip.sheet.pixelsPerUnit);
                var p = new OriginProfile { Name="Hào", Element=type, Step=Lesson.Practice };
                screen.StartSession(p,false);
                float until = Time.realtimeSinceStartup + 15;
                while (screen && Time.realtimeSinceStartup < until) yield return null;
                yield return null;
                var village = Object.FindAnyObjectByType<OriginVillage>();
                Assert.IsTrue(village);
                var effects = village.GetComponentsInChildren<OriginEffect>();
                Assert.AreEqual(1,effects.Length);
                Assert.AreEqual(clip.sheet.texture,effects[0].GetComponent<SpriteRenderer>().sprite.texture);
                Assert.AreEqual(VillageLore.For(type).Goals.Length,village.GetComponentsInChildren<Damageable>().Length);
            }
        }

        [UnityTest]
        public IEnumerator FromSelectionThroughTrainingAndHunt()
        {
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var screen = Object.FindAnyObjectByType<OriginScreen>();
            var data = screen.Settings;
            Assert.IsTrue(data.Dummy && data.Portrait && data.Elder && data.Hills);
            for (int i=0;i<5;i++) screen.Select((ElementType)i);
            var p = new OriginProfile { Name="Hào", Element=ElementType.Kim, GrowthFrom=OriginJourney.Now };
            screen.StartSession(p,false);
            float until = Time.realtimeSinceStartup + 15;
            while (screen && Time.realtimeSinceStartup < until) yield return null;
            yield return null;
            var j = Object.FindAnyObjectByType<OriginJourney>();
            Assert.IsTrue(j.Village);
            foreach (var point in new[]{new Vector2(19.4f,2.4f),new Vector2(22.8f,1),new Vector2(27.7f,1.3f),new Vector2(33.6f,2.6f)})
            {
                Move(j,point.x,point.y);
                j.Interact();
            }
            Assert.AreEqual(Lesson.Practice,p.Step);
            Move(j,36.4f,2.55f);
            var post = Object.FindObjectsByType<Damageable>().Single(d=>d.name=="Mộc nhân 2");
            Assert.IsTrue(j.GetComponent<PlayerFocus>().Focus(post.GetComponent<FocusTarget>()));
            for (int i=0;i<6;i++)
            {
                Assert.IsTrue(j.GetComponent<MeleeStrikeSkill>().TryStrike());
                Assert.AreEqual(i+1,p.Hits[1]);
                yield return new WaitForSeconds(0.65f);
            }
            Assert.AreEqual(0,j.Stats.TinhLuc);
            Assert.AreEqual(0,j.Stats.TinhNang);
            Move(j,33.6f,2.6f);
            j.Interact();
            Assert.AreEqual(2,p.OpenSlots);
            yield return Travel(j,"Map_Nha");
            Move(j,-6.1f,0.8f);
            j.Interact();
            Assert.AreEqual(1,p.Fruits);
            Move(j,9.6f,2.2f);
            j.StoreFruit(true);
            Assert.AreEqual(1,p.StoredFruit);
            j.StoreFruit(false);
            yield return Travel(j,"Map_Lang");
            Move(j,33.6f,2.6f);
            j.Interact();
            j.Interact();
            Assert.AreEqual(data.FirstGold,p.Gold);
            Assert.AreEqual(Lesson.Hunt,p.Step);
            yield return Travel(j,"Map_CanhDong");
            var enemies = Object.FindObjectsByType<EnemyController>();
            foreach (var kind in new[]{data.Scorpion,data.Wolf})
            {
                var enemy = enemies.First(e=>e.Definition==kind);
                var target = enemy.GetComponent<Damageable>();
                int count = kind == data.Scorpion ? data.ScorpionGoal : data.WolfGoal;
                for (int i=0;i<count;i++)
                {
                    enemy.Spawn(false);
                    target.ReceiveHit(999999,false,0,j.Stats);
                }
            }
            Assert.AreEqual(Lesson.Return,p.Step,$"{p.Scorpions}/{p.Wolves}");
            yield return Travel(j,"Map_Lang");
            Move(j,33.6f,2.6f);
            j.Interact();
            j.Interact();
            Assert.AreEqual(3,p.OpenSlots);
            Assert.AreEqual(data.SecondPotions,p.Potions);
            j.Save();
            var copy = JsonUtility.FromJson<OriginProfile>(JsonUtility.ToJson(p));
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var menu = Object.FindAnyObjectByType<OriginScreen>();
            menu.StartSession(copy,false);
            until = Time.realtimeSinceStartup + 15;
            while (menu && Time.realtimeSinceStartup < until) yield return null;
            yield return null;
            var resumed = Object.FindAnyObjectByType<OriginJourney>();
            Assert.AreEqual(Lesson.Complete,resumed.Profile.Step);
            Assert.AreEqual(p.Gold,resumed.Profile.Gold);
            Assert.AreEqual(p.Tl,resumed.Stats.TinhLuc);
            Assert.AreEqual(p.Fruits,resumed.Profile.Fruits);
        }
    }
}
