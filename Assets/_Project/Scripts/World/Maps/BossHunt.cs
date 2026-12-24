using System;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.World
{
    // Cùng giờ và cấu hình luôn cho đúng một cặp địa điểm / dạng trùm.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class BossHunt : MonoBehaviour
    {
        private const string DefeatedKey = "MaPhap.WorldHunt.Defeated";
        private static long _defeated, _announced;
        private static string _viewer;
        private long _window = -1;

        private const string Key = "MaPhap.Hunt.Population.v2";
        private static BeastPopulation _population;
        private static bool _test, _dirty;
        private static long _lastNight;
        private static float _save;
        private EnemyController _beast;
        private int _generation;
        public static BeastPopulation Population
        {
            get
            {
                if (_population == null || _test != Simulated)
                {
                    _test=Simulated;
                    _population=Simulated ? new BeastPopulation() :
                        JsonUtility.FromJson<BeastPopulation>(PlayerPrefs.GetString(Key,"{}")) ?? new BeastPopulation();
                }
                return _population;
            }
        }

        public static int Zone(long window) => 1+new System.Random(unchecked((int)window ^ HiddenMaps.Seed)).Next(HiddenMaps.Zones);
        public static long Now
        {
            get
            {
#if UNITY_EDITOR
                if (TestTime.HasValue) return TestTime.Value;
#endif
                return OriginJourney.Now;
            }
        }

        internal static void Save(bool force)
        {
            _dirty=true;
            if (_test || _population==null || !force && Time.unscaledTime<_save) return;
            PlayerPrefs.SetString(Key,JsonUtility.ToJson(_population));
            if(force) PlayerPrefs.Save();
            _save=Time.unscaledTime+3;
            _dirty=false;
        }

        private void OnDisable() { if(_dirty) Save(true); }
        private void OnApplicationQuit() { if(_dirty) Save(true); }
        private void OnApplicationPause(bool paused) { if(paused && _dirty) Save(true); }
        private float _poll;
        private MapInfo _map;
        private OriginJourney _player;
        private EnemyController _boss;
        private static List<(string id, string title)> _sites;

#if UNITY_EDITOR
        public static long? TestTime { get; set; }
#endif
        public static long Window(long unixSeconds)
        {
            long minute = unixSeconds / 60 + 7 * 60;
            if (minute % 60 >= HiddenMaps.HuntMinutes) return 0;
            long hour = minute / 60;
            foreach (int start in HiddenMaps.WorldBossHours)
                if (hour % 24 == start) return hour;
            return 0;
        }

        public static long Current => Window(Now);

        internal static void ResetHunts()
        {
            _announced = _defeated = 0;
            _viewer = null;
            _sites = null;
            _population=null;
            _lastNight=-1;
            _dirty=false;
            _save=0;
        }

        private static List<(string id, string title)> Sites()
        {
            if (_sites != null) return _sites;
            _sites = new List<(string, string)>();
            foreach (ElementType region in Enum.GetValues(typeof(ElementType)))
                foreach (string map in new[] { "Map_CanhDong", "Map_BiaRung", "Map_DuongMon", "Map_HangSoi" })
                    if (HiddenMaps.Find(map) == null)
                        _sites.Add((MapCatalog.Id(map, region, region, false), OriginRoute.Name(region, map) + " • " + region));
            for (int n = WorldAtlas.First; n <= WorldAtlas.Last; n++)
            {
                string key = WorldAtlas.Key(n);
                if (BeastPopulation.Eligible(n))
                    _sites.Add((MapCatalog.Id(key, default, default, false), WorldAtlas.Name(n)));
            }
            return _sites;
        }

        public static (string id, string title, HiddenMaps.Form form) Pick(long window)
        {
            if (window <= 0) return default;
            var rng = new System.Random(unchecked((int)window * 16777619 ^ HiddenMaps.Seed));
            var sites = Sites();
            var site = sites[rng.Next(sites.Count)];
            return (site.id, site.title, HiddenMaps.Forms[0]);
        }

        private static bool Simulated
        {
            get
            {
#if UNITY_EDITOR
                return TestTime.HasValue || MapMemory.TrialSession;
#else
                return false;
#endif
            }
        }

        public static bool Killed(long window) => window > 0 &&
            (_defeated == window || !Simulated && PlayerPrefs.GetInt(DefeatedKey, -1) == window);


        internal static void Record(long window)
        {
            if (window<=0 || Killed(window)) return;
            _defeated=window;
            if (!Simulated)
            {
                PlayerPrefs.SetInt(DefeatedKey,(int)window);
                PlayerPrefs.Save();
            }
        }

        internal static EnemyController Template(HiddenMaps.Form form)
        {
            var source = Resources.Load<GameObject>("Atlas/" + form.template);
            foreach (var actor in source.GetComponentsInChildren<EnemyController>(true))
                if (actor.Definition.Rank is EnemyRank.ThuLinh or EnemyRank.Boss) return actor;
            throw new InvalidOperationException("Thiếu mẫu trùm " + form.name);
        }

        internal void Setup(MapInfo map, OriginJourney player)
        {
            _map = map;
            _player = player;
            Check();
        }

        private void Update()
        {
            if (Time.unscaledTime < _poll || !_player || MapTravel.Busy) return;
            _poll = Time.unscaledTime + 0.5f;
            Check();
        }

        private void Check()
        {
            long window = Current;

            var pop=Population;
            int rev=pop.Revision;
            pop.Tick(Now);
            if (_dirty || rev!=pop.Revision) Save(false);
            if (pop.LastNight>0 && pop.LastNight!=_lastNight && Now-pop.LastNight<3)
            {
                _lastNight=pop.LastNight;
                CombatText.Show(_player.transform.position+Vector3.up,"Linh khí biến động, một số Huyền Thú đã thức tỉnh!",CombatText.Notice);
            }
            var pick=Pick(window);
            if (window>0 && !Killed(window))
            {
                string viewer=_player.Profile.Element+"/"+_player.Profile.Name;
                if (_announced!=window || _viewer!=viewer)
                {
                    _announced=window;
                    _viewer=viewer;
                    CombatText.Show(_player.transform.position+Vector3.up,
                        pick.form.name+" • "+pick.title+" • Khu "+Zone(window),CombatText.Notice);
                }
            }
            bool here=window>0 && !Killed(window) && pick.id==_map.RoomId && Zone(window)==_player.Profile.Zone;
            if (_boss && _boss.Stats.IsDead && _boss.State!=EnemyState.Dead) return;
            if (_boss && (!here || _window!=window)) Remove(ref _boss);
            _window=window;
            if(here && !_boss) _boss=Spawn(pick.form,null);
            var slot=pop.At(WorldAtlas.Number(_player.Here),_player.Profile.Zone);
            if(_beast && _beast.Stats.IsDead && _beast.State!=EnemyState.Dead) return;
            Vector3? position=null;
            if (_beast && (slot==null || _generation!=slot.Generation || _beast.Youth==slot.Awake))
            {
                if (slot!=null && _generation==slot.Generation) position=_beast.transform.position;
                Remove(ref _beast);
            }
            if(slot==null || _map.SafeZone || _map.Hidden!=null) return;
            if(!_beast)
            {
                _generation=slot.Generation;
                _beast=Spawn(slot.Form,slot,position);
            }
            _beast.RefreshHunt();
        }

        private static void Remove(ref EnemyController actor)
        {
            actor.transform.parent.gameObject.SetActive(false);
            Destroy(actor.transform.parent.gameObject);
            actor=null;
        }

        private EnemyController Spawn(HiddenMaps.Form form, BeastPopulation.Slot slot,Vector3? position=null)
        {
            var holder=new GameObject("WorldHunt");
            holder.SetActive(false);
            holder.transform.SetParent(transform,false);
            var actor=Instantiate(Template(form),holder.transform,false);
            actor.ConfigureHunt(form,slot==null ? _window : -1,slot);
            if(slot==null) actor.BossMilestone+=OnMilestone;
            Vector2 at=position.HasValue ? (Vector2)position.Value : Landing(actor);
            if(slot!=null && slot.Species is 0 or 3)
            {
                if(!position.HasValue) at.y+=1.2f;
                actor.ConfigureFlight(actor.Definition,at.x);
            }
            actor.transform.position=at;
            actor.SetWalkRange(at.x-5,at.x+5);
            actor.SetPatrolRange(new Vector2(at.x-1,at.x+1));
            holder.SetActive(true);
            actor.RestoreHunt();
            if (slot!=null)
            {
                if(slot.Awake) actor.gameObject.AddComponent<ContractPet>().Bind(form.contract,slot.Species);
            }
            return actor;
        }

        private void OnMilestone(CharacterStats participant,int milestone)
        {
            var source=Damageable.Find(participant);
            if(!source || !source.TryGetComponent<OriginJourney>(out var journey)) return;
            var state=journey.Profile.Pass;
            if(state.LastWorld!=_window) {state.LastWorld=_window;state.WorldMarks=0;}
            int bit=1<<(milestone-1);
            if((state.WorldMarks&bit)!=0) return;
            state.WorldMarks|=bit;
            CombatText.Show(source.transform.position+Vector3.up,$"Mốc săn trùm {milestone}/10",CombatText.Notice);
        }

        private Vector2 Landing(EnemyController boss)
        {
            // Tìm mặt đất phẳng cách cổng và đàn quái, chỉ làm một lần khi sinh.
            Physics2D.SyncTransforms();
            var gates = FindObjectsByType<MapExit>();
            var foes = FindObjectsByType<EnemyController>();
            float height = boss.Definition.Sprite.bounds.extents.y * boss.Definition.BodyScale;
            float width = Mathf.Max(.5f, boss.Definition.Sprite.bounds.extents.x * boss.Definition.BodyScale);
            float end = transform.Find("MapBounds/Wall_Right").position.x;
            Vector2 best = default;
            float score = -1;
            for (float x = _map.StartPosition.x + 3; x < end - 2; x += .75f)
            {
                foreach (var hit in Physics2D.RaycastAll(new Vector2(x, _map.HeightRange.y), Vector2.down, _map.HeightRange.y + 6f))
                {
                    if (hit.collider.isTrigger || hit.rigidbody || hit.normal.y < .999f) continue;
                    float gap = Mathf.Abs(x - _map.StartPosition.x);
                    foreach (var gate in gates) gap = Mathf.Min(gap, Mathf.Abs(x - gate.transform.position.x));
                    if (gap < 3f) continue;
                    foreach (var foe in foes)
                        if (!foe.IsFlying) gap = Mathf.Min(gap, Mathf.Abs(x - foe.Home.x));
                    if (gap <= score) continue;
                    Vector2 foot = hit.point;
                    if (!hit.collider.OverlapPoint(foot + new Vector2(-width, -.04f)) ||
                        !hit.collider.OverlapPoint(foot + new Vector2(width, -.04f))) continue;
                    best = foot + Vector2.up * height;
                    score = gap;
                }
            }
            if (score >= 0) return best;
            foreach (var foe in foes)
                if (!foe.IsFlying) return foe.Home + Vector2.up * (height - foe.Definition.Sprite.bounds.extents.y * foe.Definition.BodyScale);
            return (Vector2)_map.StartPosition + Vector2.right * 5f;
        }
    }
}
