using System.Collections;
using System.Collections.Generic;
using MaPhap.Core;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MaPhap.World
{
    /// <summary>
    /// Sang map khác: mang theo nhân vật, HUD và linh thú nên chỉ số, hồi chiêu, Vàng giữ nguyên.
    /// Scene nào cũng có sẵn nhân vật để bấm Play trực tiếp; khi đến bằng lối đi thì bản có sẵn đó bị bỏ.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class MapTravel : MonoBehaviour
    {
        private const float FadeTime = 0.16f;

        private static MapTravel _running;

        public static bool Busy => _running != null;

        private readonly List<GameObject> _carried = new List<GameObject>();
        private PlayerMotor2D _player;
        private Rigidbody2D _body;
        private string _exit;
        private string _destination;
#if UNITY_EDITOR
        private int? _trialVillage;
        private bool _trialStation;

        internal static bool TrialJump(PlayerMotor2D player, string scene, int village, bool station)
        {
            if (!player.TryGetComponent<OriginJourney>(out var journey) || !journey.Profile.IsTrial ||
                !Go(player, scene)) return false;
            // Làng hiện tại vẫn đọc Profile trong lúc màn hình chuyển cảnh.
            _running._trialVillage = village;
            _running._trialStation = station;
            return true;
        }
#endif
        private Image _curtain;

        /// <summary>Đi tới <paramref name="exit"/> của <paramref name="scene"/>. Không ghi lối thì đến điểm xuất phát của map.</summary>
        public static bool Go(PlayerMotor2D player, string scene, string exit = null, bool evenIfDead = false, int zone = 0)
        {
            if (Busy || player == null || !Application.CanStreamedLevelBeLoaded(OriginRoute.Template(scene))) return false;
            var journey = player.GetComponent<OriginJourney>();
            if (zone < 0 || zone > HiddenMaps.Zones || zone != 0 && (!journey || scene != journey.Here)) return false;
            string denial = HiddenMaps.Denial(scene, player.GetComponent<CharacterStatsComponent>().Stats.TinhLuc,profile:journey ? journey.Profile : null);
            if (denial != null)
            {
                Combat.CombatText.Show(player.transform.position + Vector3.up, denial, Combat.CombatText.Notice);
                return false;
            }
            int target=WorldAtlas.Number(scene);
            bool trial = journey && journey.Profile.IsTrial;
            if (trial && (player.IsDashing || !evenIfDead && journey.Stats.IsDead)) return false;
            if(!trial && journey && !AtlasStage.Preview && zone==0 && (journey.Here, target) is ("Map_W11",13) or ("Map_W17",18) &&
                (target>journey.Profile.Pass.Through || target==18 && journey.Stats.TinhLuc<1000000000))
            {
                Combat.CombatText.Show(player.transform.position+Vector3.up,target==13?"Trả MQ-12 tại Thác Bạc":"Hạ Thủ Vệ và đạt 1 tỷ TL",Combat.CombatText.Notice);
                return false;
            }
            if (!trial && !Server.World.MapAccess.CanTravel(scene, journey != null ? journey.Here : null,
                journey != null && journey.Profile.CanEnterClusterTwo, player.IsDashing,
                !evenIfDead && player.GetComponent<CharacterStatsComponent>().Stats.IsDead, evenIfDead, AtlasStage.Preview, journey ? journey.Profile.Pass.Through : 12, zone != 0)) return false;
            if (zone != 0) journey.Profile.Zone = zone;
            var go = new GameObject("MapTravel");
            DontDestroyOnLoad(go);
            _running = go.AddComponent<MapTravel>();
            _running._player = player;
            _running._body = player.GetComponent<Rigidbody2D>();
            _running._exit = exit;
            _running._destination = scene;
            _running.StartCoroutine(_running.Run(OriginRoute.Template(scene)));
            return true;
        }

        private IEnumerator Run(string scene)
        {
            BuildCurtain();
            _body.simulated = false; // đứng yên và không trúng đòn trong lúc chuyển
            foreach (ActiveSkill s in _player.GetComponents<ActiveSkill>()) s.CancelRunning();
            var auto = _player.GetComponent<PlayerAutoAttack>();
            if (auto != null) auto.Stop();
            yield return Fade(0f, 1f);

            Carry(_player.gameObject);
            var focus = _player.GetComponent<PlayerFocus>();
            if (focus != null && focus.Marker != null) Carry(focus.Marker.gameObject);
            foreach (HudController hud in FindObjectsByType<HudController>()) Carry(hud.gameObject);
            foreach (SpiritPet pet in FindObjectsByType<SpiritPet>()) Carry(pet.gameObject);

            SceneManager.sceneLoaded += OnLoaded;
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
            SceneManager.sceneLoaded -= OnLoaded;
            _body.simulated = true;
            yield return Fade(1f, 0f);
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnLoaded;
            if (_running == this) _running = null;
        }

        private void Carry(GameObject go)
        {
            DontDestroyOnLoad(go);
            _carried.Add(go);
        }

        /// <summary>Chạy sau Awake, trước Start của scene mới.</summary>
        private void OnLoaded(Scene scene, LoadSceneMode mode)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.GetComponent<PlayerMotor2D>() != null || root.GetComponent<HudController>() != null || root.name == PlayerFocus.MarkerName)
                {
                    root.SetActive(false);
                    Destroy(root);
                }
            foreach (GameObject go in _carried)
                if (go != null) SceneManager.MoveGameObjectToScene(go, scene); // về lại scene thường, không treo mãi giữa các map

            var map = FindAnyObjectByType<MapInfo>();
            if (_player.TryGetComponent<OriginJourney>(out var journey))
            {
#if UNITY_EDITOR
                if (_trialVillage.HasValue && journey.Profile.IsTrial)
                {
                    journey.Profile.LastVillage = _trialVillage.Value;
                    journey.Profile.AtStation = _trialStation;
                }
#endif
                RegionalMap.Install(map, journey.Profile, _destination);
            }
            MapExit exit = null;
            foreach (MapExit e in FindObjectsByType<MapExit>())
                if (e.name == _exit) exit = e;
            Vector3 at = exit != null ? exit.ArrivePosition : map.StartPosition;
            // Cửa hang theo tuyến có trần thấp. Luôn đặt nhân vật dưới vòm khi vào hang.
            if (exit != null && exit.Kind == MapExitKind.Side && _player.IsFlying &&
                (journey == null || _destination != "Map_HangSoi"))
                at.y = Mathf.Clamp(_player.transform.position.y, at.y, map.HeightRange.y);
            if (exit != null && exit.Kind == MapExitKind.Top) _player.SetFlying(true);
            _player.transform.position = at;
            _body.position = at;
            _body.linearVelocity = Vector2.zero;

            foreach (GameObject go in _carried)
            {
                if (go == null) continue;
                var hud = go.GetComponent<HudController>();
                if (hud != null) hud.SetMapName(map.DisplayName);
                if (go.GetComponent<SpiritPet>() != null) go.transform.position = at + new Vector3(-0.8f, 1.1f, 0f);
            }
            var follow = FindAnyObjectByType<CameraFollow2D>();
            if (follow != null) follow.SetTarget(_player.transform);
            if (journey != null) journey.EnterMap(_destination);
        }

        private void BuildCurtain()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var image = new GameObject("Curtain", typeof(RectTransform));
            image.transform.SetParent(transform, false);
            var rect = (RectTransform)image.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            _curtain = image.AddComponent<Image>();
            _curtain.raycastTarget = false;
            _curtain.color = Color.clear;
        }

        private IEnumerator Fade(float from, float to)
        {
            for (float t = 0f; t < FadeTime; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f))
            {
                _curtain.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, t / FadeTime));
                yield return null;
            }
            _curtain.color = new Color(0f, 0f, 0f, to);
        }
    }
}
