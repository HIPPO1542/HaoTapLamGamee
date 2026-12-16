using MaPhap.Skills;
using MaPhap.Stats;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MaPhap.Editor
{
    /// <summary>Lệnh hỗ trợ chơi thử, chỉ có trong Unity Editor khi đang Play. Không thuộc game.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class PlaytestMenu
    {
        private const string GainPath = "MaPhap/Chơi thử/Thêm 10 triệu Tinh Lực + Tinh Năng";
        private const string RestorePath = "MaPhap/Chơi thử/Hồi đầy HP và KI (phím F8)";

        private const string FullKiPath = "MaPhap/Chơi thử/KI tối đa, luôn đầy";
        private const string FullKiKey = "MaPhap.Playtest.FullKi";

        /// <summary>Chỉ số tạm để thử chiêu. Mặc định bật; test tự động không bị ảnh hưởng.</summary>
        private static bool FullKi
        {
            get => EditorPrefs.GetBool(FullKiKey, true);
            set => EditorPrefs.SetBool(FullKiKey, value);
        }

        private static bool _active = !Application.isBatchMode;
        private static MeleeStrikeSkill _player;
        private static CharacterStats _boosted;

        [InitializeOnLoadMethod]
        private static void ListenKey()
        {
            EditorApplication.update -= CheckKey;
            EditorApplication.update += CheckKey;
        }

        private static int _keyFrame;

        private static void CheckKey()
        {
            if (!Application.isPlaying || Time.frameCount == _keyFrame) return;
            _keyFrame = Time.frameCount;
            if (Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame) Restore();
            if (_active && FullKi) KeepKiFull();
        }

        private static void KeepKiFull()
        {
            if (_player == null)
            {
                if (Time.frameCount % 15 != 0) return;
                _player = Object.FindAnyObjectByType<MeleeStrikeSkill>();
                if (_player == null) return;
            }
            CharacterStats me = _player.GetComponent<CharacterStatsComponent>().Stats;
            if (!ReferenceEquals(me, _boosted))
            {
                _boosted = me;
                RaiseKiToCap(me);
            }
            me.RestoreKi(me.MaxKi);
        }

        /// <summary>Đưa KI gốc lên trần của mốc hiện tại, các chỉ số gốc khác giữ nguyên.</summary>
        public static void RaiseKiToCap(CharacterStats me) => me.ResetBase(new StatSettings
        {
            BaseHp = me.BaseHp,
            BaseKi = System.Math.Max(me.BaseKi, me.CurrentCaps.MaxKi),
            BaseCongLuc = me.BaseCongLuc,
            BaseGiap = me.BaseGiap,
            BaseChiMang = me.BaseChiMang,
        });

        [MenuItem(FullKiPath, priority = 0)]
        private static void ToggleFullKi() => FullKi = !FullKi;

        [MenuItem(FullKiPath, true)]
        private static bool ShowFullKi()
        {
            Menu.SetChecked(FullKiPath, FullKi);
            return true;
        }

        private static CharacterStats Player()
        {
            var skill = Object.FindAnyObjectByType<MeleeStrikeSkill>();
            return skill != null ? skill.GetComponent<CharacterStatsComponent>().Stats : null;
        }

        [MenuItem(GainPath)]
        private static void Gain() => Player()?.GainTinh(10_000_000);

        [MenuItem(RestorePath)]
        private static void Restore() => Player()?.RestoreAll();

        [MenuItem(GainPath, true)]
        [MenuItem(RestorePath, true)]
        private static bool OnlyWhenPlaying() => Application.isPlaying;
    }
}