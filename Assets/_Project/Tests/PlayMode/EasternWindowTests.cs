#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using MaPhap.UI;
using MaPhap.Combat;
using MaPhap.Stats;
using MaPhap.Enemies;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MaPhap.Tests
{
    public class EasternWindowTests
    {
        [UnityTest]
        public IEnumerator BossHudTracksChannelAndBreak()
        {
            yield return TestArena.Load();
            yield return null;
            var wolf=Object.FindObjectsByType<EnemyController>().First(e=>e.Definition.DisplayName.StartsWith("Sói"));
            var definition=Object.Instantiate(wolf.Definition);
            definition.SetupRank(EnemyRank.Boss,1f,0f,10f,.5f,2f);
            wolf.Setup(definition,null,wolf.GetComponent<Collider2D>(),wolf.Nameplate);
            wolf.Spawn(false);
            wolf.Stats.ResetBase(new StatSettings{BaseHp=10000,BaseKi=100});
            wolf.Stats.PayHp(3500);
            yield return null;
            var view=Object.FindAnyObjectByType<TargetFrameView>();
            view.Show(wolf.GetComponent<FocusTarget>());
            var boss=view.transform.Find("TargetFrame/BossBar");
            Assert.IsTrue(boss && boss.gameObject.activeInHierarchy);
            Assert.AreEqual(10,boss.Find("Track").childCount);
            Assert.IsTrue(boss.Find("Cast").gameObject.activeSelf);
            Assert.AreEqual(.65f,((RectTransform)boss.Find("Track/Fill")).anchorMax.x,.001f);
            yield return new WaitForSeconds(.3f);
            view.Show(wolf.GetComponent<FocusTarget>());
            Assert.Greater(((RectTransform)boss.Find("Cast/Fill")).anchorMax.x,0);
            wolf.Stats.PayHp(650);
            view.Show(wolf.GetComponent<FocusTarget>());
            Assert.IsFalse(boss.Find("Cast").gameObject.activeSelf);
            Object.Destroy(definition);
        }

        [UnityTest]
        public IEnumerator PetSheetsHaveEightyPointFrames()
        {
            var preview=new GameObject("Atlas",typeof(RectTransform)).AddComponent<PetElementVisuals>();
            for(int species=0;species<4;species++)
            for(int stage=0;stage<4;stage++)
            for(int i=0;i<5;i++)
            {
                var frame=preview.Frame(species,stage,i);
                Assert.AreEqual(new Rect(i*160,(3-stage)*160,160,160),frame.rect);
                Assert.AreEqual(FilterMode.Point,frame.texture.filterMode);
                Assert.AreSame(frame,preview.Frame(species,stage,i));
            }
            Object.Destroy(preview.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator WarmWindowsRetainEveryViewAcrossRepeatedToggles()
        {
            void Click(string id) => Object.FindObjectsByType<Button>().Single(b=>b.name==id).onClick.Invoke();
            MapMemory.Clear();
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var title=Object.FindAnyObjectByType<OriginScreen>();
            Click("TrialAccount");
            while(title) yield return null;
            yield return new WaitForSecondsRealtime(.45f);
            var hud=Object.FindAnyObjectByType<HudController>();
            var pet=Object.FindAnyObjectByType<CompanionPanel>();
            var counter=Object.FindAnyObjectByType<OriginCounter>();
            var shop=Object.FindAnyObjectByType<OriginJourney>().Lore.Shop;
            void Cycle()
            {
                hud.SetMenuOpen(true);
                for(int t=0;t<5;t++) hud.ShowTab(t);
                pet.Open(0);
                Assert.IsFalse(hud.transform.Find("MenuPanel").gameObject.activeSelf);
                pet.Open(5);
                hud.SetMenuOpen(false);
                counter.Show(shop);
                Click("Other");
                Click("Items");
                counter.Close();
                Click("TrialOpen");
                for(int i=0;i<3;i++) Click("TrialTab"+i);
                Click("TrialClose");
            }
            Cycle();
            yield return null;
            var windows=Resources.FindObjectsOfTypeAll<Canvas>().Where(c=>c && c.gameObject.scene==hud.gameObject.scene &&
                (c.name is "TrialMenu" or "LinhThu" or "Bến và chợ" || c.transform==hud.transform)).ToArray();
            Assert.AreEqual(4,windows.Length);
            Transform[] Snapshot() => windows.SelectMany(c=>c.GetComponentsInChildren<Transform>(true)).ToArray();
            var views=Snapshot();
            for(int n=0;n<8;n++)
            {
                Cycle();
                yield return null;
                CollectionAssert.AreEquivalent(views,Snapshot());
            }
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            MapMemory.Clear();
        }
    }
}
#endif
