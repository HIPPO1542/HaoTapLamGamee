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
using UnityEngine.UI;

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

        private static IEnumerator StartProfile(OriginProfile profile)
        {
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var screen = Object.FindAnyObjectByType<OriginScreen>();
            screen.StartSession(profile, false);
            float until = Time.realtimeSinceStartup + 15;
            while (screen && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsFalse(screen);
            yield return null;
            yield return null;
        }

        private static void Hunt(OriginJourney j, EnemyDefinition form, int count, bool assist = false)
        {
            var enemy = Object.FindObjectsByType<EnemyController>().First(e=>e.Definition==form);
            var victim = enemy.GetComponent<Damageable>();
            var other = new Stats.CharacterStats(Stats.StatSettings.Default);
            for (int i=0;i<count;i++)
            {
                enemy.Spawn(false);
                if (assist) victim.ReceiveHit(1,false,100,j.Stats);
                victim.ReceiveHit(999999,false,100,assist ? other : j.Stats);
            }
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator PreviewNoCooldownCanRecastAndReplacePet()
        {
            yield return StartProfile(new OriginProfile { Name="Mây", Element=ElementType.Kim, Map="Map_Nha" });
            var j = Object.FindAnyObjectByType<OriginJourney>();
            j.GetComponent<SkillUnlocks>().PreviewSkills(true, true);
            var buff = j.GetComponent<SupportSkill>();
            Assert.IsTrue(buff.TryCast());
            Assert.IsFalse(buff.TryCast());
            var skills = j.GetComponents<ActiveSkill>();
            Assert.AreEqual(8, skills.Length);
            foreach (var skill in skills) skill.PreviewNoCooldown = true;
            Assert.IsTrue(skills.All(s => s.CurrentCooldown == 0f && s.CooldownRemaining == 0f));
            Assert.IsTrue(buff.TryCast());
            Assert.IsTrue(buff.TryCast());
            var variants = j.GetComponent<PlayerVariant>();
            variants.Select(variants.Choices.ToList().FindIndex(v => v.Type == VariantType.TrieuHoan));
            var attack = j.GetComponent<VariantAttackSkill>();
            Assert.IsTrue(attack.TryCast());
            var previous = attack.Pet;
            Assert.IsTrue(attack.TryCast());
            Assert.AreNotSame(previous, attack.Pet);
            Assert.AreEqual(0f, attack.CooldownRemaining);
            yield return null;
            Assert.IsTrue(previous == null && attack.Pet != null);
            foreach (var skill in skills) skill.PreviewNoCooldown = false;
            Assert.IsTrue(buff.TryCast());
            Assert.Greater(buff.CooldownRemaining, 0f);
            Assert.IsFalse(buff.TryCast());
        }

        [UnityTest]
        public IEnumerator PreviewAllSkillsKeepsCampaignLocksAndHome()
        {
            var profile = new OriginProfile { Name="Mây", Element=ElementType.Moc, Map="Map_Nha" };
            yield return StartProfile(profile);
            var j = Object.FindAnyObjectByType<OriginJourney>();
            var slots = j.GetComponent<SkillUnlocks>();
            var element = j.GetComponent<PlayerElement>();
            var variant = j.GetComponent<PlayerVariant>();
            var domain = j.GetComponent<PlayerDomain>();
            int original = profile.OpenSlots;
            long ki = j.Stats.BaseKi;
            slots.PreviewSkills(true, true);
            Assert.IsTrue(element.enabled && variant.enabled && domain.enabled);
            Assert.AreEqual(5,element.Elements.Count);
            Assert.AreEqual(3,variant.Choices.Count);
            Assert.AreEqual(3,domain.Choices.Count);
            element.Next();
            variant.Select(2);
            domain.Select(1);
            Assert.IsTrue(j.GetComponents<ActiveSkill>().All(s=>s.Unlocked));
            Assert.IsFalse(slots.IsUnlocked(9));
            yield return Travel(j,"Map_Lang");
            j.Save();
            Assert.AreEqual(original,profile.OpenSlots);
            Assert.AreEqual(ki,profile.Base.BaseKi);
            Assert.AreEqual(ElementType.Moc,profile.Element);
            Assert.IsTrue(slots.IsUnlocked(8));
            slots.PreviewSkills(false,false);
            Assert.IsFalse(slots.FreePreviewKi);
            Assert.IsFalse(element.enabled || variant.enabled || domain.enabled);
            Assert.AreEqual((int)ElementType.Moc,element.Index);
            for(int i=1;i<=8;i++) Assert.AreEqual(i<=original,slots.IsUnlocked(i));
        }
#endif

        [UnityTest]
        public IEnumerator WoodRouteSupportsBothExtendedGates()
        {
            var p = new OriginProfile { Name="Mầm", Element=ElementType.Moc, Step=Lesson.Complete, Map="Map_Lang" };
            yield return StartProfile(p);
            var j = Object.FindAnyObjectByType<OriginJourney>();
            foreach (string scene in new[] { "Map_Lang","Map_BiaRung" })
            {
                if (scene != j.Here) yield return Travel(j,scene);
                var map = Object.FindAnyObjectByType<MapInfo>();
                float edge = j.Village ? VillageLayout.WoodRight : RegionalMap.WoodForestRight;
                var exit = map.GetComponentsInChildren<MapExit>().Single(e=>e.Kind==MapExitKind.Side && e.transform.position.x>0);
                Assert.AreEqual(edge-0.3f,exit.transform.position.x,0.01f);
                Assert.AreEqual(edge+0.5f,map.transform.Find("MapBounds/Wall_Right").position.x,0.01f);
                Assert.IsNotNull(map.transform.Find("Không khí/Butterfly"));
                Move(j,exit.ArrivePosition.x,exit.ArrivePosition.y);
                yield return new WaitForSeconds(0.5f);
                Assert.IsTrue(j.GetComponent<PlayerMotor2D>().IsGrounded);
                Assert.That(Camera.main.WorldToViewportPoint(j.transform.position).x,Is.InRange(0f,1f));
                var road = exit.TargetScene;
                var back = exit.TargetExit;
                Assert.IsTrue(MapTravel.Go(j.GetComponent<PlayerMotor2D>(),road,back));
                yield return Arrive();
                var returnGate=Object.FindObjectsByType<MapExit>().Single(e=>e.name==back);
                Assert.IsTrue(MapTravel.Go(j.GetComponent<PlayerMotor2D>(),scene,returnGate.TargetExit));
                yield return Arrive();
                Assert.AreEqual(edge-2f,j.transform.position.x,0.15f);
            }
        }

        [UnityTest]
        public IEnumerator CampaignFiveRoutesFromForestToGate()
        {
            for (int i=0;i<5;i++)
            {
                var p = new OriginProfile { Name="Mây", Element=(ElementType)i, Step=Lesson.Complete, Map="Map_BiaRung" };
                yield return StartProfile(p);
                var j = Object.FindAnyObjectByType<OriginJourney>();
                var targets = j.Data.Targets(p.Element);
                StringAssert.Contains(targets.forest.DisplayName,j.Objective);
                Hunt(j,targets.forest,50,true);
                Assert.AreEqual(10,p.Quests.Fangs(j.Data));
                yield return Travel(j,"Map_Lang");
                Move(j,j.Layout.Mentor,j.Layout.Standing(j.Layout.Mentor).y);
                long before = j.Stats.TinhLuc;
                long gold = j.Gold;
                j.Interact();
                Assert.AreEqual(before+8000,j.Stats.TinhLuc);
                Assert.AreEqual(gold+600,j.Gold);
                Assert.IsTrue(j.GetComponent<SkillUnlocks>().IsUnlocked(4));
                Move(j,j.Layout.Smith,j.Layout.Standing(j.Layout.Smith).y);
                p.CombatUntil = 0;
                j.Interact();
                Button ButtonNamed(string name) => Object.FindObjectsByType<Button>().Single(b=>b.name==name);
                ButtonNamed("PracticeSet").onClick.Invoke();
                ButtonNamed("PracticeGloves").onClick.Invoke();
                if (p.Quests.Retrying)
                {
                    for (int n=0;n<10;n++) p.Quests.Record("Map_BiaRung",targets.forest,targets,j.Data);
                    p.Quests.Practice(p,j.Data,2,0);
                }
                Assert.IsTrue(p.Inventory.ReadyForForge);
                j.GetComponent<OriginCounter>().Close();
                Move(j,j.Layout.Mentor,j.Layout.Standing(j.Layout.Mentor).y);
                j.Interact();
                Assert.IsTrue(j.GetComponent<SkillUnlocks>().IsUnlocked(5));
                Assert.AreEqual(1,p.Crystals);
                Assert.AreEqual(1,p.Inventory.Counts[22]);
                yield return Travel(j,"Map_DuongMon");
                Hunt(j,targets.road,80);
                yield return Travel(j,"Map_Lang");
                Move(j,j.Layout.Mentor,j.Layout.Standing(j.Layout.Mentor).y);
                j.Interact();
                Assert.AreEqual(Chapter.Den,p.Quests.Stage);
                var hud = Object.FindAnyObjectByType<HudController>();
                hud.SetMenuOpen(true);
                hud.ShowTab(0);
                yield return new WaitForSecondsRealtime(0.15f);
                ButtonNamed("Capsule").onClick.Invoke();
                Assert.IsFalse(p.Quests.Capsule);
                hud.SetMenuOpen(false);
                Assert.IsNotNull(Object.FindAnyObjectByType<HudController>().BagPage.Find("Viewport/Content/BagSlot_34"));
                j.Interact();
                Assert.IsFalse(p.Quests.Accepted);
                j.Stats.GainTinh(15000000-j.Stats.TinhLuc);
                j.Interact();
                Assert.IsTrue(p.Quests.Accepted);
                yield return Travel(j,"Map_HangSoi");
                var king = Object.FindObjectsByType<EnemyController>().Single(e=>e.Definition==targets.boss);
                king.GetComponent<Damageable>().ReceiveHit(999999,false,100,new Stats.CharacterStats(Stats.StatSettings.Default));
                Assert.IsFalse(p.Quests.Boss);
                if (i%2==0) Hunt(j,targets.boss,1,true);
                Hunt(j,targets.elite,5);
                if (i%2!=0) Hunt(j,targets.boss,1,true);
                Assert.IsNotNull(GameObject.Find("Dấu răng trong đá/Cub"));
                Assert.IsTrue(p.Quests.Ready(p.Inventory,j.Data));
                Assert.IsFalse(p.CanEnterClusterTwo);
                j.Save();
                p = JsonUtility.FromJson<OriginProfile>(JsonUtility.ToJson(p));
                p.Map = "Map_Lang";
                yield return StartProfile(p);
                j = Object.FindAnyObjectByType<OriginJourney>();
                Assert.AreEqual(35,p.Inventory.Size);
                Move(j,j.Layout.Mentor,j.Layout.Standing(j.Layout.Mentor).y);
                gold = j.Gold;
                before = j.Stats.TinhLuc;
                j.Interact();
                j.Interact();
                Assert.AreEqual(2,p.Crystals);
                Assert.AreEqual(gold+1200,j.Gold);
                Assert.AreEqual(before+150000,j.Stats.TinhLuc);
                Assert.IsTrue(p.CanEnterClusterTwo);
                yield return Travel(j,"Map_DuongMon");
                Assert.AreEqual(OriginRoute.Town,Object.FindObjectsByType<MapExit>().Single(e=>e.name=="Exit_Cum2").TargetScene);
            }
        }

        [UnityTest]
        public IEnumerator CampaignSideMarkersAndTurnIns()
        {
            var p = new OriginProfile { Name="San", Element=ElementType.Thuy, Step=Lesson.Complete, Tl=9000000, Map="Map_CanhDong" };
            p.Quests.Stage = Chapter.Den;
            yield return StartProfile(p);
            var j = Object.FindAnyObjectByType<OriginJourney>();
            void Inspect()
            {
                var marker = GameObject.Find("QuestMarker");
                Assert.IsNotNull(marker,j.LocationId);
                Assert.IsNotNull(marker.transform.Find("Prop").GetComponent<SpriteRenderer>().sprite);
                var at = marker.transform.position;
                Move(j,at.x,at.y+0.8f);
                j.Interact();
            }
            Inspect();
            yield return Travel(j,"Map_BiaRung");
            Inspect();
            yield return Travel(j,"Map_DuongMon");
            Inspect();
            Assert.IsTrue(p.Quests.SideReady);
            yield return Travel(j,"Map_Lang");
            Move(j,j.Layout.Mentor,j.Layout.Standing(j.Layout.Mentor).y);
            j.Interact();
            Assert.AreEqual(Bridge.Caravan,p.Quests.Side);
            yield return Travel(j,"Map_DuongMon");
            for (int n=0;n<3;n++)
            {
                Inspect();
                Hunt(j,j.Data.Targets(p.Element).road,10);
                Assert.AreEqual(n+1,p.Quests.Posts);
            }
            yield return Travel(j,"Map_Lang");
            Move(j,j.Layout.Dock,j.Layout.Standing(j.Layout.Dock).y);
            j.Interact();
            Assert.AreEqual(Bridge.Pipe,p.Quests.Side);
            yield return Travel(j,"Map_DuongMon");
            Inspect();
            yield return Travel(j,"Map_HangSoi");
            Inspect();
            yield return Travel(j,"Map_Lang");
            Move(j,j.Layout.Dock,j.Layout.Standing(j.Layout.Dock).y);
            p.CombatUntil = 0;
            Assert.IsTrue(j.Board(null));
            yield return Arrive();
            Move(j,-3.3f,0.8f);
            j.Interact();
            Assert.AreEqual(Bridge.Finished,p.Quests.Side);
            Assert.GreaterOrEqual(j.Stats.TinhLuc,13900000);
            Assert.IsFalse(p.CanEnterClusterTwo);
        }

        [UnityTest]
        public IEnumerator CampaignVisitDoesNotGiveCredit()
        {
            var p = new OriginProfile { Name="Mây",Element=ElementType.Hoa,Step=Lesson.Complete,LastVillage=1,Map="Map_BiaRung" };
            yield return StartProfile(p);
            var j = Object.FindAnyObjectByType<OriginJourney>();
            Hunt(j,j.Data.Targets(ElementType.Kim).forest,5);
            Assert.AreEqual(0,p.Quests.Forest);
            p.Quests.Forest = 50;
            yield return Travel(j,"Map_Lang");
            Move(j,j.Layout.Mentor,j.Layout.Standing(j.Layout.Mentor).y);
            j.Interact();
            Assert.AreEqual(Chapter.Forest,p.Quests.Stage);
            Assert.AreEqual(3,p.OpenSlots);
        }

        private static Transform CheckAmbience(string id,int npcCount,string expected)
        {
            var active = Object.FindObjectsByType<MapAmbience>();
            Assert.AreEqual(1,active.Length,id);
            var root = active[0].transform.Find("Không khí");
            Assert.IsTrue(root,id);
            Assert.That(root.childCount,Is.InRange(1,48),id);
            Assert.IsNotNull(root.Find(expected),id+" "+expected);
            Assert.AreEqual(npcCount,Object.FindObjectsByType<NpcIdle>().Length,id);
            Assert.IsEmpty(root.GetComponentsInChildren<Collider2D>(),id);
            var sprites = root.GetComponentsInChildren<SpriteRenderer>();
            foreach (var sr in sprites)
            {
                Assert.AreSame(sprites[0].sprite.texture,sr.sprite.texture,id);
                Assert.AreEqual(FilterMode.Point,sr.sprite.texture.filterMode);
                Assert.AreEqual(32,sr.sprite.pixelsPerUnit);
            }
            return root;
        }

        [UnityTest]
        public IEnumerator StationAndVillageMotionKeepsFeetAndInteractionsFixed()
        {
            var p = new OriginProfile { Name="Cỏ",Element=ElementType.Moc,Step=Lesson.Complete };
            yield return StartProfile(p);
            var j = Object.FindAnyObjectByType<OriginJourney>();
            foreach (bool station in new[] {false,true})
            {
                if (station)
                {
                    Move(j,j.Layout.Dock,j.Layout.Standing(j.Layout.Dock).y);
                    Assert.IsTrue(j.Board(null));
                    yield return Arrive();
                }
                var root = CheckAmbience(j.LocationId,station ? 2 : 5,station ? "Orbit" : "Leaf");
                var particles = root.GetComponentsInChildren<SpriteRenderer>();
                var npc = Object.FindObjectsByType<NpcIdle>().Select(n=>n.GetComponent<SpriteRenderer>()).ToArray();
                var baseline = npc.Select(n=>n.bounds.min.y).ToArray();
                var x = npc.Select(n=>n.transform.position.x).ToArray();
                var size = npc.Select(n=>n.transform.localScale).ToArray();
                var original = npc.Select(n=>n.sprite).ToArray();
                var anchor = npc.Select(n=>n.transform.localPosition).ToArray();
                var moved = new bool[npc.Length];
                var initial = particles.Select(n=>n.transform.position).ToArray();
                if (station) Move(j,6.5f,0.8f);
                else Move(j,j.Layout.Smith,j.Layout.Standing(j.Layout.Smith).y);
                string action = station ? "Lâm Phong" : j.Lore.Smith;
                for (int frame=0;frame<9;frame++)
                {
                    yield return new WaitForSeconds(0.14f);
                    Assert.AreEqual(action,j.ActionText());
                    for (int i=0;i<npc.Length;i++)
                    {
                        Assert.AreEqual(baseline[i],npc[i].bounds.min.y,0.001f,npc[i].name);
                        Assert.AreEqual(x[i],npc[i].transform.position.x,0.001f,npc[i].name);
                        Assert.AreEqual(size[i],npc[i].transform.localScale,npc[i].name);
                        Assert.AreEqual(anchor[i],npc[i].transform.localPosition,npc[i].name);
                        Assert.AreEqual(original[i].bounds,npc[i].sprite.bounds,npc[i].name);
                        moved[i] |= npc[i].sprite != original[i];
                    }
                }
                Assert.IsTrue(moved.All(changed=>changed),j.LocationId);
                Assert.IsTrue(particles.Where((n,i)=>n.enabled && (n.transform.position-initial[i]).sqrMagnitude>0.002f).Any());
                Assert.AreEqual(particles.Length,root.childCount);
            }
        }

        [UnityTest]
        public IEnumerator RouteResumesAllMapsAndAlignsHud()
        {
            var ids = new System.Collections.Generic.HashSet<string>();
            for (int i=0; i<5; i++)
            {
                var p = new OriginProfile { Name="Hào", Element=(ElementType)i, Step=Lesson.Complete };
                foreach (string map in new[] { "Map_Lang","Map_CanhDong","Map_BiaRung","Map_DuongMon",
                    "Map_HangSoi","Map_TanTich","Map_Nha" })
                {
                    p.Map=map;
                    p.Step = map=="Map_CanhDong" ? Lesson.Hunt : Lesson.Complete;
                    yield return StartProfile(p);
                    var j = Object.FindAnyObjectByType<OriginJourney>();
                    Assert.AreEqual(map,j.Here);
                    Assert.IsTrue(ids.Add(j.LocationId));
                    var effects = CheckAmbience(j.LocationId,j.Village ? 5 : 0,map == "Map_HangSoi" ? "Glint" : "Leaf");
                    if (j.Village) Assert.IsNotNull(effects.Find("Ember"));
                    var visuals = effects.parent.GetComponentsInChildren<SpriteRenderer>();
                    foreach(var sr in visuals)
                    {
                        bool villageWater=j.Village && sr.name=="Đường làng" && p.Element is ElementType.Moc or ElementType.Thuy;
                        if(sr.name=="Nuoc" || villageWater)
                            Assert.IsTrue(sr.sharedMaterial.IsKeywordEnabled("STREAM"),j.LocationId);
                        if(sr.name=="Cau")
                            Assert.IsFalse(sr.sharedMaterial.IsKeywordEnabled("STREAM"),j.LocationId);
                    }
                    if (map == "Map_HangSoi")
                        Assert.IsFalse(visuals.Any(v=>v.sharedMaterial && v.sharedMaterial.name == "Mây trôi"));
                    else
                    {
                        Assert.IsTrue(visuals.Any(v=>v.sharedMaterial && v.sharedMaterial.name=="Mây trôi"),j.LocationId);
                        foreach (var plant in visuals.Where(v=>v.name is "Cay_1" or "Tán cây" or "Bui_Tron" or "LauSay" or "DuongXi"))
                        {
                            Assert.AreEqual("Gió trên tán lá",plant.sharedMaterial.name,j.LocationId);
                            var props = new MaterialPropertyBlock();
                            plant.GetPropertyBlock(props);
                            Assert.Greater(props.GetVector("_Wind").y,0,plant.name);
                        }
                    }
                    if (map == "Map_HangSoi") Assert.IsNotNull(effects.Find("Drop"),j.LocationId);
                    if (p.Element == ElementType.Thuy) Assert.IsNotNull(effects.Find("Reflection"),j.LocationId);
                    Assert.IsEmpty(Object.FindObjectsByType<TreasureChest>(FindObjectsInactive.Include),j.LocationId);
                    if (OriginRoute.IsField(map) || map=="Map_Nha")
                    {
                        var level = Object.FindAnyObjectByType<RegionalMap>();
                        Assert.IsNotNull(level,j.LocationId);
                        Physics2D.SyncTransforms();
                        var ground = level.GetComponentsInChildren<PolygonCollider2D>();
                        foreach (var prop in level.GetComponentsInChildren<SpriteRenderer>())
                        {
                            if (!prop.name.StartsWith("Da_") && prop.name!="Cong_PhongAn") continue;
                            var bounds = prop.bounds;
                            for (int point=0;point<=8;point++)
                            {
                                var foot=new Vector2(Mathf.Lerp(bounds.min.x+0.01f,bounds.max.x-0.01f,point/8f),
                                    bounds.min.y+0.01f);
                                Assert.IsTrue(ground.Any(g=>g.OverlapPoint(foot)),
                                    $"{j.LocationId} {prop.name} bị hở ở {foot}");
                            }
                        }
                        foreach (var e in level.GetComponentsInChildren<EnemyController>())
                        {
                            if (e.IsFlying) continue; // Kiểm tra khoảng bay trong SkyPatrolTests.
                            var half = e.Definition.Sprite.bounds.extents * e.Definition.BodyScale;
                            var feet = e.Home - Vector2.up * half.y;
                            // Tâm có thể ở trên nền bằng nhưng một bên chân vẫn lấn ra dốc.
                            foreach (float dx in new[] { -half.x, 0f, half.x })
                            {
                                var point = feet + Vector2.right * dx;
                                var hits = Physics2D.RaycastAll(point + Vector2.up * 0.12f,Vector2.down,0.25f);
                                Assert.IsTrue(hits.Any(h=>!h.collider.isTrigger && h.rigidbody==null &&
                                    h.transform.IsChildOf(level.transform) && h.normal.y > 0.9999f &&
                                    Mathf.Abs(h.point.y - feet.y) < 0.01f), $"{j.LocationId} {e.name} {point}");
                            }
                        }
                        foreach (var exit in level.GetComponentsInChildren<MapExit>())
                            Assert.IsFalse(Physics2D.OverlapPointAll(exit.ArrivePosition)
                                .Any(c=>!c.isTrigger && c.transform.IsChildOf(level.transform) && c.attachedRigidbody==null),
                                $"{j.LocationId} {exit.name}");
                    }
                    if (map=="Map_CanhDong")
                    {
                        var prey=Object.FindObjectsByType<EnemyController>().Where(e => !e.IsFlying).ToArray();
                        Assert.AreEqual(9,prey.Length);
                        Assert.AreEqual(5,prey.Count(e=>e.Definition.Archetype==j.Data.Scorpion));
                        Assert.AreEqual(4,prey.Count(e=>e.Definition.Archetype==j.Data.Wolf));
                        foreach (var model in new[]{j.Data.Scorpion,j.Data.Wolf})
                        {
                            var target = prey.First(e=>e.Definition.Archetype==model);
                            StringAssert.Contains(target.Definition.DisplayName,j.Objective);
                            target.GetComponent<Damageable>().ReceiveHit(99999,false,0,j.Stats);
                        }
                        Assert.AreEqual(1,p.Scorpions);
                        Assert.AreEqual(1,p.Wolves);
                    }
                    var hud = Object.FindAnyObjectByType<HudController>();
                    if (map!="Map_Nha") Assert.AreEqual(OriginRoute.Name(p.Element,map),hud.MapName);
                    if (map=="Map_HangSoi" || map=="Map_TanTich")
                        Assert.IsTrue(Object.FindObjectsByType<EnemyController>().Any(e=>e.Definition.Rank==EnemyRank.Boss));
                    var frame = (RectTransform)hud.transform.Find("PlayerFrame");
                    var quest = (RectTransform)GameObject.Find("Hành trình/Quest").transform;
                    var eat = (RectTransform)GameObject.Find("Hành trình/Eat").transform;
                    Vector3[] a = new Vector3[4], b = new Vector3[4], c = new Vector3[4];
                    frame.GetWorldCorners(a);
                    quest.GetWorldCorners(b);
                    eat.GetWorldCorners(c);
                    Assert.AreEqual(a[0].x,b[0].x,1);
                    Assert.AreEqual(a[2].x,b[2].x,1);
                    Assert.AreEqual(b[0].x,c[0].x,1);
                    Assert.Greater(a[0].y,b[1].y);
                    Assert.Greater(b[0].y,c[1].y);
                    Assert.GreaterOrEqual(a[0].x,Screen.safeArea.xMin);
                    Assert.LessOrEqual(a[2].y,Screen.safeArea.yMax);
                    Assert.GreaterOrEqual(c[0].y,Screen.safeArea.yMin);
                }
            }
            Assert.AreEqual(35,ids.Count);
        }

        [UnityTest]
        public IEnumerator RouteKeepsBossRespawnsSeparateAcrossFerryTrips()
        {
            MapMemory.Clear();
            var p = new OriginProfile { Name="Hào", Element=ElementType.Hoa, Step=Lesson.Complete, Map="Map_HangSoi" };
            yield return StartProfile(p);
            var j = Object.FindAnyObjectByType<OriginJourney>();
            EnemyController King() => Object.FindObjectsByType<EnemyController>().Single(e=>e.Definition.Rank==EnemyRank.Boss);
            King().GetComponent<Damageable>().ReceiveHit(50000,false,100,j.Stats);
            // EnemyController chốt sổ sát thương rồi mới chuyển trạng thái trong Update.
            yield return null;
            yield return null;
            Assert.AreEqual(EnemyState.Dead,King().State);
            foreach (var target in new[]{ElementType.Thuy,ElementType.Hoa})
            {
                yield return Travel(j,"Map_Lang");
                Move(j,j.Layout.Dock,j.Layout.Standing(j.Layout.Dock).y);
                p.CombatUntil = 0;
                Assert.IsTrue(j.Board(null));
                yield return Arrive();
                Assert.AreEqual("Transit/VanMon",j.LocationId);
                Move(j,6.5f,0.8f);
                Assert.IsTrue(j.Board(target));
                yield return Arrive();
                yield return Travel(j,"Map_CanhDong");
                yield return Travel(j,"Map_BiaRung");
                var door = Object.FindObjectsByType<MapExit>().Single(e=>e.name=="Exit_HangSoi");
                var motor = j.GetComponent<PlayerMotor2D>();
                Move(j,door.transform.position.x,12);
                motor.SetFlying(true);
                Assert.IsTrue(MapTravel.Go(motor,door.TargetScene,door.TargetExit));
                yield return Arrive();
                var arrival = Object.FindObjectsByType<MapExit>().Single(e=>e.name=="Exit_BiaRung");
                Assert.LessOrEqual(j.transform.position.y,arrival.ArrivePosition.y+0.5f);
                Assert.AreEqual($"C1/{target}/Map_HangSoi",j.LocationId);
                Assert.AreEqual($"Fauna_{target}",King().Definition.Sprite.texture.name);
                Assert.AreEqual(target==p.Element,King().State==EnemyState.Dead);
                Assert.AreEqual(2,Object.FindObjectsByType<EnemyController>().Count(e=>e.Definition.Rank==EnemyRank.Thuong));
            }
            MapMemory.Clear();
        }

        [UnityTest]
        public IEnumerator RouteGateNeedsTurnInAndReturnsToVisitedTrail()
        {
            var p = new OriginProfile { Name="Hào", Element=ElementType.Kim, Step=Lesson.Complete, Tl=15000000,
                LastVillage=(int)ElementType.Tho+1, Map="Map_DuongMon" };
            yield return StartProfile(p);
            var j = Object.FindAnyObjectByType<OriginJourney>();
            MapExit Exit(string id) => Object.FindObjectsByType<MapExit>().Single(e=>e.name==id);
            Assert.IsEmpty(Exit("Exit_Cum2").TargetScene);
            Assert.IsFalse(MapTravel.Go(j.GetComponent<PlayerMotor2D>(),OriginRoute.Town));
            p.Mq06TurnedIn = true; // Bản lưu thử sau khi đã trả MQ-06.
            yield return Travel(j,"Map_BiaRung");
            yield return Travel(j,"Map_DuongMon");
            var gate=Exit("Exit_Cum2");
            Assert.AreEqual(OriginRoute.Town,gate.TargetScene);
            Assert.IsTrue(MapTravel.Go(j.GetComponent<PlayerMotor2D>(),gate.TargetScene,gate.TargetExit));
            yield return Arrive();
            Assert.IsTrue(j.Town);
            Assert.AreEqual("C2/ThacBac",j.LocationId);
            CheckAmbience(j.LocationId,0,"Leaf");
            Assert.AreEqual(0,Object.FindObjectsByType<TreasureChest>().Length);
            var back=Exit("Exit_Nha");
            Assert.IsTrue(MapTravel.Go(j.GetComponent<PlayerMotor2D>(),back.TargetScene,back.TargetExit));
            yield return Arrive();
            Assert.AreEqual("C1/Tho/Map_DuongMon",j.LocationId);
            Assert.AreEqual(ElementType.Kim,p.Element);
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
                var art = screen.Settings.Village(type);
                Assert.AreEqual(type,screen.Settings.Element(type).Type);
                Assert.AreEqual(FilterMode.Point,art.panorama.texture.filterMode);
                Assert.AreEqual(32,art.panorama.pixelsPerUnit);
                var p = new OriginProfile { Name="Hào", Element=type, Step=Lesson.Practice };
                screen.StartSession(p,false);
                float until = Time.realtimeSinceStartup + 15;
                while (screen && Time.realtimeSinceStartup < until) yield return null;
                yield return null;
                var village = Object.FindAnyObjectByType<OriginVillage>();
                Assert.IsTrue(village);
                var posts = Object.FindObjectsByType<Damageable>()
                    .Where(target => target.name.StartsWith("Mộc nhân ")).ToArray();
                Assert.IsNotEmpty(posts, type.ToString());
                var positions = posts.Select(post => post.transform.position).ToArray();
                for (int sample = 0; sample < 5; sample++)
                {
                    yield return new WaitForSeconds(0.32f);
                    for (int index = 0; index < posts.Length; index++)
                        Assert.AreEqual(positions[index], posts[index].transform.position, type.ToString());
                }
                var stage = village.GetComponent<VillageStage>();
                Assert.AreEqual(art.panorama,stage.Panorama);
                Assert.IsTrue(art.smith && art.shop && art.hall && art.landmark && art.tree && art.prop);
                Assert.AreEqual(0,village.GetComponentsInChildren<OriginEffect>().Length);
                var j = Object.FindAnyObjectByType<OriginJourney>();
                Assert.AreEqual(type,j.Layout.Type);
                Assert.IsTrue(j.Village);
                Assert.IsTrue(art.elder && art.mentor);
                Assert.IsEmpty(village.GetComponentsInChildren<TreasureChest>(true));
                Assert.IsEmpty(Object.FindObjectsByType<EnemyController>());
                Physics2D.SyncTransforms();
                foreach(float x in new[]{j.Layout.Elder,j.Layout.First,j.Layout.Second,j.Layout.Mentor,
                    j.Layout.Smith,j.Layout.Shop,j.Layout.Dock,j.Layout.Courier,j.Layout.Yard})
                {
                    Vector3 point=j.Layout.Standing(x);
                    Assert.IsTrue(village.GetComponent<PolygonCollider2D>().OverlapPoint(point-Vector3.up*0.9f));
                    Assert.IsFalse(village.GetComponent<PolygonCollider2D>().OverlapPoint(point));
                    Move(j,point.x,point.y);
                    if (x==j.Layout.Smith) Assert.AreEqual(j.Lore.Smith,j.ActionText());
                    if (x==j.Layout.Shop) Assert.AreEqual(j.Lore.Shop,j.ActionText());
                    if (x==j.Layout.Dock) Assert.AreEqual("Trạm Vân Môn",j.ActionText());
                }
                Assert.AreEqual(VillageLore.For(type).Goals.Length,village.GetComponentsInChildren<Damageable>().Length);
                var motor = j.GetComponent<PlayerMotor2D>();
                var input = new SkillTestRig.TestInput();
                motor.SetInput(input);
                Move(j,-8,j.Layout.Standing(-8).y);
                yield return new WaitForSeconds(0.2f);
                float previous = Time.timeScale;
                try
                {
                    Time.timeScale = 5;
                    input.MoveValue = Vector2.right;
                    float end = Time.time+18;
                    var body = motor.GetComponent<Rigidbody2D>();
                    while (body.position.x < VillageLayout.WoodRight-2 && Time.time < end)
                    {
                        yield return new WaitForFixedUpdate();
                        Assert.Greater(body.position.y, j.Layout.Height(body.position.x)+0.35f);
                    }
                    input.MoveValue = Vector2.zero;
                    Assert.GreaterOrEqual(body.position.x,VillageLayout.WoodRight-2,$"Kẹt đường làng {type} ở {body.position}");
                }
                finally { Time.timeScale = previous; }
            }
        }

        [UnityTest]
        public IEnumerator DistantNpcWalksThenTalksAndYieldsToInput()
        {
            var p=new OriginProfile{Name="Linh",Element=ElementType.Moc};
            yield return StartProfile(p);
            var j=Object.FindAnyObjectByType<OriginJourney>();
            var motor=j.GetComponent<PlayerMotor2D>();
            var input=new SkillTestRig.TestInput();
            motor.SetInput(input);
            void Tap(string who)=>GameObject.Find("Hành trình/TalkTo_"+who).GetComponent<Button>().onClick.Invoke();
            float x=j.transform.position.x;
            Tap(j.Lore.Smith);
            yield return new WaitForSeconds(0.25f);
            Assert.Less(j.transform.position.x,x);
            Assert.IsNull(GameObject.Find("Đối thoại"));
            input.MoveValue=Vector2.right;
            yield return null;
            yield return null;
            input.MoveValue=Vector2.zero;
            Assert.AreEqual(Vector2.zero,motor.AutoMove);
            Tap(j.Lore.Smith);
            input.Jump=true;
            yield return null;
            yield return null;
            Assert.AreEqual(Vector2.zero,motor.AutoMove);
            yield return new WaitForSeconds(1);
            Tap(j.Lore.Elder);
            yield return new WaitForSeconds(0.12f);
            Tap(j.Lore.Smith);
            float end=Time.time+5;
            while(!GameObject.Find("Đối thoại") && Time.time<end) yield return null;
            Assert.IsNotNull(GameObject.Find("Đối thoại"));
            Assert.AreEqual(j.Lore.Smith,j.ActionText());
            Assert.IsTrue(motor.IsGrounded);
            Assert.IsFalse(motor.FacingRight);
            Assert.AreEqual(Vector2.zero,motor.AutoMove);
            Assert.AreEqual(Lesson.Elder,p.Step);
        }

        [UnityTest]
        public IEnumerator NpcDialogRequiresChoiceAndSeparatesSpeechFromQuest()
        {
            var p=new OriginProfile{Name="Linh",Element=ElementType.Moc};
            yield return StartProfile(p);
            var j=Object.FindAnyObjectByType<OriginJourney>();
            var tracker=j.GetComponent<OriginTracker>();
            void Press(string path) => GameObject.Find(path).GetComponent<Button>().onClick.Invoke();
            Move(j,j.Layout.Elder,j.Layout.Standing(j.Layout.Elder).y);
            Press("Hành trình/TalkTo_"+j.Lore.Elder);
            yield return null;
            Assert.AreEqual(Lesson.Elder,p.Step);
            Assert.IsNotNull(GameObject.Find("Đối thoại/Speech/Portrait/NPC").GetComponent<Image>().sprite);
            Assert.IsTrue(GameObject.Find("Đối thoại/Speech").GetComponentsInChildren<Text>().Any(t=>t.text==j.Lore.Story));
            Press("Đối thoại/Speech/Close");
            Assert.AreEqual(Lesson.Elder,p.Step);
            tracker.BeginInteraction();
            Press("Đối thoại/Speech/Choose");
            Assert.AreEqual(Lesson.Inspect,p.Step);
            Press("Đối thoại/Speech/Close");
            yield return new WaitForSecondsRealtime(0.9f);
            var bubble=GameObject.Find("Hành trình/Quest/Bubble");
            Assert.IsTrue(bubble.GetComponentsInChildren<Text>().Any(t=>t.text.Contains(j.Lore.ClueA)));
            Assert.IsFalse(bubble.GetComponentsInChildren<Text>().Any(t=>t.text.Contains(j.Lore.Story)));
            Move(j,j.Layout.Shop,j.Layout.Standing(j.Layout.Shop).y);
            tracker.BeginInteraction();
            Assert.IsFalse(j.GetComponent<OriginCounter>().Open);
            Press("Đối thoại/Speech/Choose");
            Assert.IsTrue(j.GetComponent<OriginCounter>().Open);
            j.GetComponent<OriginCounter>().Close();
        }

        [UnityTest]
        public IEnumerator SpiritFliesOnlyForMessagesAndLeavesNoClickTarget()
        {
            var p=new OriginProfile { Name="Mây",Element=ElementType.Moc,Step=Lesson.Complete };
            yield return StartProfile(p);
            var j=Object.FindAnyObjectByType<OriginJourney>();
            var root=GameObject.Find("Hành trình/Quest").transform;
            var spirit=(RectTransform)root.Find("Đốm Ngọc");
            var bubble=root.Find("Bubble").gameObject;
            yield return new WaitForSecondsRealtime(0.65f);
            Assert.IsTrue(bubble.activeInHierarchy);
            float rest=spirit.anchoredPosition.x;
            yield return new WaitForSecondsRealtime(4.5f);
            Assert.IsFalse(bubble.activeSelf);
            Assert.IsFalse(spirit.gameObject.activeSelf);
            Assert.IsFalse(root.GetComponentsInChildren<Graphic>().Any(g=>g.raycastTarget));

            j.GetComponent<OriginTracker>().Notify("Tin từ trưởng làng");
            yield return new WaitForSecondsRealtime(0.16f);
            Assert.IsTrue(spirit.gameObject.activeSelf);
            Assert.Less(spirit.anchoredPosition.x,rest);
            Assert.IsFalse(bubble.activeSelf);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.IsTrue(bubble.activeSelf);
            Assert.IsTrue(bubble.GetComponentsInChildren<Text>().Any(t=>t.text=="Tin từ trưởng làng"));
            yield return new WaitForSecondsRealtime(3.65f);
            Assert.IsFalse(spirit.gameObject.activeSelf);

            var hud=Object.FindAnyObjectByType<HudController>();
            hud.SetMenuOpen(true);
            hud.ShowTab(0);
            hud.QuestPage.Find("Nhật ký/Guide").GetComponent<Button>().onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.7f);
            Assert.IsTrue(bubble.activeInHierarchy);
            yield return Travel(j,"Map_CanhDong");
            yield return new WaitForSecondsRealtime(0.6f);
            var newRoot=GameObject.Find("Hành trình/Quest").transform;
            Assert.IsFalse(newRoot.Find("Đốm Ngọc").gameObject.activeSelf,
                string.Join(" ",newRoot.GetComponentsInChildren<Text>().Select(t=>t.text)));
            Assert.IsFalse(newRoot.Find("Bubble").gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator SpiritOpensQuestAndCounterConfirmsOnlyOnce()
        {
            var p=new OriginProfile {Name="Linh",Element=ElementType.Hoa,Step=Lesson.Complete,Gold=3000,Potions=2,Fruits=3};
            yield return StartProfile(p);
            var hud=Object.FindAnyObjectByType<HudController>();
            var j=Object.FindAnyObjectByType<OriginJourney>();
            var counter=j.GetComponent<OriginCounter>();
            void Press(string name,string parent=null) => Object.FindObjectsByType<Button>()
                .Single(b=>b.name==name && (parent==null || b.transform.parent.name==parent)).onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.65f);
            var bubble=GameObject.Find("Hành trình/Quest/Bubble");
            Assert.IsNotNull(bubble);
            p.Quests.Forest=3;
            yield return new WaitForSecondsRealtime(0.95f);
            Assert.IsTrue(bubble.GetComponentsInChildren<Text>().Any(t=>t.text.Contains("3/50")));
            Press("Đốm Ngọc");
            Assert.IsTrue(hud.MenuOpen);
            Assert.AreEqual(0,hud.CurrentTab);
            Assert.IsTrue(hud.QuestPage.GetComponentsInChildren<Text>().Any(t=>t.text.Contains("Nanh")));
            Press("Guide");
            Assert.IsFalse(hud.MenuOpen);
            Move(j,j.Layout.Shop,j.Layout.Standing(j.Layout.Shop).y);
            j.Interact();
            Press("Sell","Item21");
            Press("Cancel");
            Assert.AreEqual(2,p.Potions);
            Press("Sell","Item21");
            Press("Accept","Card");
            Assert.AreEqual(1,p.Potions);
            Assert.AreEqual(3020,j.Gold);
            Assert.IsFalse(Object.FindObjectsByType<Button>().Any(b=>b.name=="Sell" && b.transform.parent.name=="Item29"));
            counter.Close();
            hud.SetMenuOpen(true);
            hud.ShowTab(4);
            Press("Trade");
            Press("Give","Item21");
            Press("Plus");
            Press("Lock","Draft");
            Assert.IsNotNull(GameObject.Find("Bến và chợ/Left/List/Content/Item21"));
            Assert.AreEqual(3020,j.Gold);
            Assert.AreEqual(1,p.Potions);
            counter.Close();
            Assert.IsTrue(hud.GetComponent<Canvas>().enabled);
        }

        [UnityTest]
        public IEnumerator BuyAndWearFromButtonsThenResumeAtGuestCounter()
        {
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var screen = Object.FindAnyObjectByType<OriginScreen>();
            var p = new OriginProfile { Name="Mầm",Element=ElementType.Moc,Gold=3000,Step=Lesson.Complete };
            screen.StartSession(p,false);
            float until = Time.realtimeSinceStartup+15;
            while (screen && Time.realtimeSinceStartup<until) yield return null;
            yield return null;
            var j = Object.FindAnyObjectByType<OriginJourney>();
            Move(j,j.Layout.Smith,j.Layout.Standing(j.Layout.Smith).y);
            j.Interact();
            Button[] offers = Object.FindObjectsByType<Button>().Where(b=>b.name=="Gold").ToArray();
            Assert.AreEqual(4,offers.Length);
            offers.Single(b=>b.transform.parent.name=="Product6").onClick.Invoke();
            Assert.AreEqual(3000,j.Gold);
            Object.FindObjectsByType<Button>().Single(b=>b.name=="Accept" && b.transform.parent.name=="Card").onClick.Invoke();
            Assert.AreEqual(0,j.Gold);
            j.GetComponent<OriginCounter>().Close();
            long attack = j.Stats.CongLuc;
            var hud = Object.FindAnyObjectByType<HudController>();
            hud.SetMenuOpen(true);
            var bag=hud.BagPage.Find("Viewport/Content");
            hud.BagPage.Find("Items").GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(-((RectTransform)bag.Find("Capacity")).anchoredPosition.y,((RectTransform)bag).anchoredPosition.y);
            var icon=bag.Find("BagSlot_0/Cell/Symbol").GetComponent<Image>();
            Assert.IsTrue(icon.enabled);
            Assert.AreEqual("Gloves",icon.sprite.name);
            hud.BagPage.GetComponentsInChildren<Button>().Single(b=>b.name=="BagSlot_0").onClick.Invoke();
            Assert.Greater(j.Stats.CongLuc,attack);
            Assert.IsTrue(p.Inventory.Worn[2]);
            hud.BagPage.Find("Gear").GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(Vector2.zero,((RectTransform)bag).anchoredPosition);
            Assert.AreEqual(OriginBag.Name(6),bag.Find("Equipment_2/Item").GetComponent<Text>().text);
            j.Save();
            var save = JsonUtility.FromJson<OriginProfile>(JsonUtility.ToJson(p));
            save.LastVillage = (int)ElementType.Kim+1;
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var entry = Object.FindAnyObjectByType<OriginScreen>();
            entry.StartSession(save,false);
            until = Time.realtimeSinceStartup+15;
            while (entry && Time.realtimeSinceStartup<until) yield return null;
            yield return null;
            var guest = Object.FindAnyObjectByType<OriginJourney>();
            Assert.Greater(guest.Stats.CongLuc,attack);
            foreach (float x in new[]{guest.Layout.Smith,guest.Layout.Shop})
            {
                Move(guest,x,guest.Layout.Standing(x).y);
                guest.Interact();
                Assert.IsTrue(guest.GetComponent<OriginCounter>().Open);
                Assert.IsFalse(Object.FindObjectsByType<Button>().Any(b=>b.name=="Gold" || b.name=="Crystal"));
                guest.GetComponent<OriginCounter>().Close();
            }
        }

        [UnityTest]
        public IEnumerator HomeShopsAndGuestTravel()
        {
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var screen = Object.FindAnyObjectByType<OriginScreen>();
            var p = new OriginProfile { Name="Hào",Element=ElementType.Hoa,Gold=900000,Crystals=30,Step=Lesson.Hunt };
            screen.StartSession(p,false);
            float until = Time.realtimeSinceStartup+15;
            while (screen && Time.realtimeSinceStartup<until) yield return null;
            yield return null;
            var j = Object.FindAnyObjectByType<OriginJourney>();
            Move(j,j.Layout.Dock,j.Layout.Standing(j.Layout.Dock).y);
            Assert.IsFalse(j.Board(null));
            p.Step = Lesson.Complete;
            Move(j,j.Layout.Smith,j.Layout.Standing(j.Layout.Smith).y);
            j.Interact();
            Assert.IsTrue(j.GetComponent<OriginCounter>().Open);
            Assert.IsNotNull(j.Buy(8));
            Assert.IsNotNull(j.Buy(OriginBag.Potion));
            for (int id=12;id<=15;id++) Assert.IsNull(j.Buy(id));
            Assert.AreEqual(891000,j.Gold);
            long attack = j.Stats.CongLuc;
            Assert.IsTrue(j.ToggleGear(14,true));
            Assert.Greater(j.Stats.CongLuc,attack);
            Assert.IsTrue(j.ToggleGear(14,false));
            Assert.AreEqual(attack,j.Stats.CongLuc);
            j.GetComponent<OriginCounter>().Close();
            Move(j,j.Layout.Shop,j.Layout.Standing(j.Layout.Shop).y);
            j.Interact();
            Assert.IsNull(j.Buy(OriginBag.Potion));
            Assert.AreEqual(1,p.Potions);
            Assert.IsNull(j.Buy(OriginBag.Hammer,true));
            Assert.AreEqual(15,p.Crystals);
            Assert.AreEqual(1,p.Inventory.Counts[28]);
            Move(j,j.Layout.Dock,j.Layout.Standing(j.Layout.Dock).y);
            Assert.IsTrue(j.Board(null));
            yield return Arrive();
            Assert.IsTrue(j.Station);
            Assert.IsNotNull(Object.FindAnyObjectByType<OriginStation>());
            Assert.AreEqual(0,Object.FindObjectsByType<MapExit>().Length);
            Move(j,6.5f,0.8f);
            j.Interact();
            Assert.IsTrue(j.Board(ElementType.Thuy));
            yield return Arrive();
            Assert.AreEqual("Bích Hải Thôn",j.Lore.Name);
            Assert.AreEqual(ElementType.Hoa,p.Element);
            long gold = j.Gold;
            Move(j,j.Layout.Smith,j.Layout.Standing(j.Layout.Smith).y);
            j.Interact();
            Assert.IsNotNull(j.Buy(8));
            Assert.IsNotNull(j.Buy(12));
            j.GetComponent<OriginCounter>().Close();
            Move(j,j.Layout.Shop,j.Layout.Standing(j.Layout.Shop).y);
            j.Interact();
            Assert.IsNotNull(j.Buy(OriginBag.Potion));
            Assert.IsNotNull(j.Buy(OriginBag.Hammer,true));
            Assert.AreEqual(gold,j.Gold);
            Assert.AreEqual(15,p.Crystals);
            Assert.AreEqual(1,p.Potions);
            Assert.AreEqual(1,p.Inventory.Counts[28]);
            yield return Travel(j,"Map_CanhDong");
            yield return Travel(j,"Map_Lang");
            Assert.AreEqual(ElementType.Thuy,p.Local);
            Move(j,j.Layout.Dock,j.Layout.Standing(j.Layout.Dock).y);
            Assert.IsTrue(j.Board(ElementType.Hoa));
            yield return Arrive();
            Assert.AreEqual(ElementType.Hoa,p.Local);
            Assert.AreEqual(j.Layout.Dock,j.transform.position.x,0.2f);
            foreach (var destination in new[]{ElementType.Kim,ElementType.Moc,ElementType.Tho,ElementType.Hoa})
            {
                Assert.IsTrue(j.Board(null));
                yield return Arrive();
                Move(j,6.5f,0.8f);
                Assert.IsTrue(j.Board(destination));
                yield return Arrive();
                Assert.AreEqual(destination,p.Local);
                Assert.AreEqual(ElementType.Hoa,p.Element);
                Assert.AreEqual(VillageLore.For(destination).Name,j.Lore.Name);
            }
            Assert.AreEqual(gold,j.Gold);
            Assert.AreEqual(15,p.Crystals);
        }

        private static IEnumerator Arrive()
        {
            float until = Time.realtimeSinceStartup+15;
            while (MapTravel.Busy && Time.realtimeSinceStartup<until) yield return null;
            Assert.IsFalse(MapTravel.Busy);
            yield return null;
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
            foreach (float x in new[]{j.Layout.Elder,j.Layout.First,j.Layout.Second,j.Layout.Mentor})
            {
                Move(j,x,j.Layout.Standing(x).y);
                j.Interact();
            }
            Assert.AreEqual(Lesson.Practice,p.Step);
            Move(j,j.Layout.Yard-0.8f,j.Layout.Standing(j.Layout.Yard).y);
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
            Move(j,j.Layout.Mentor,j.Layout.Standing(j.Layout.Mentor).y);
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
            Move(j,j.Layout.Mentor,j.Layout.Standing(j.Layout.Mentor).y);
            j.Interact();
            j.Interact();
            Assert.AreEqual(data.FirstGold,p.Gold);
            Assert.AreEqual(Lesson.Hunt,p.Step);
            yield return Travel(j,"Map_CanhDong");
            var enemies = Object.FindObjectsByType<EnemyController>();
            foreach (var kind in new[]{data.Scorpion,data.Wolf})
            {
                var enemy = enemies.First(e=>e.Definition.Archetype==kind);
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
            Move(j,j.Layout.Mentor,j.Layout.Standing(j.Layout.Mentor).y);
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
