using MaPhap.Stats;
using MaPhap.UI;
using MaPhap.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MaPhap.Player
{
    /// <summary>Điều khiển qua motor để giữ va chạm, tốc độ và điều kiện bay của nhân vật.</summary>
    internal sealed class PlayerPointMove
    {
        private readonly PlayerMotor2D _motor;
        private readonly PlayerAutoAttack _attack;
        private readonly CharacterStatsComponent _stats;
        private HudController _hud;
        private MapExit[] _exits;
        private Scene _scene;
        private MapExit _exit;
        private Vector2 _goal;
        private int _jump;
        private float _blocked, _deadline, _best;
        private bool _walking, _hasExit, _jumped;

        internal PlayerPointMove(PlayerMotor2D motor, PlayerAutoAttack attack)
        {
            _motor = motor;
            _attack = attack;
            if (motor) _stats = motor.GetComponent<CharacterStatsComponent>();
        }

        private bool Blocked => MapTravel.Busy || (_stats && _stats.Stats.IsDead) ||
            (_hud && (_hud.MenuOpen || _hud.DeathPanelOpen || _hud.Dialogue?.Open == true ||
                (_hud.Counter && _hud.Counter.Open)));

        internal bool AcceptClick()
        {
            var scene = SceneManager.GetActiveScene();
            if (_exits == null || _scene != scene)
            {
                _scene = scene;
                _hud = Object.FindAnyObjectByType<HudController>();
                _exits = Object.FindObjectsByType<MapExit>();
            }
            if (Blocked) return false;
            Stop();
            if (_hud) _hud.Dialogue?.StopWalking();
            return true;
        }

        internal void Begin(Vector2 point)
        {
            if (!_motor || _motor.IsDashing) return;
            _exit = null;
            foreach (var gate in _exits)
                if (gate && gate.isActiveAndEnabled && gate.Hit(point)) { _exit = gate; break; }
            _hasExit = _exit != null;
            _goal = _exit ? (Vector2)_exit.transform.position : FloorAt(point);
            if (_exit && _exit.Kind == MapExitKind.Top) _goal.x = _motor.transform.position.x;
            else if (_motor.IsFlying) _motor.SetFlying(false);
            _walking = true;
            _jumped = false;
            _jump = _motor.JumpSequence;
            _blocked = 0;
            _best = float.PositiveInfinity;
            Tick();
        }

        private static Vector2 FloorAt(Vector2 point)
        {
            // Bấm nền trời vẫn chạy dưới đất. Chỉ nhảy lên bục khi có mặt đứng.
            foreach (var hit in Physics2D.RaycastAll(point + Vector2.up * 0.75f, Vector2.down, 64f))
                if (!hit.collider.isTrigger && !hit.rigidbody && hit.fraction > 0 && hit.normal.y > 0.65f)
                    return hit.point + Vector2.up * 0.8f;
            return new Vector2(point.x, float.NegativeInfinity);
        }

        internal void Stop()
        {
            if (!_walking) return;
            _walking = false;
            if (_motor && (!_attack || !_attack.Active)) _motor.AutoMove = Vector2.zero;
        }

        internal void Tick()
        {
            if (!_walking) return;
            if (Blocked || _scene != SceneManager.GetActiveScene() || (_attack && _attack.Active) ||
                (_hasExit && (!_exit || !_exit.isActiveAndEnabled)) || _motor.IsDashing ||
                _jump != _motor.JumpSequence || (_motor.Input != null && _motor.Input.Move.sqrMagnitude > 0.01f))
            {
                Stop();
                return;
            }

            Vector2 delta = _goal - (Vector2)_motor.transform.position;
            float dx = Mathf.Abs(delta.x);
            bool top = _exit && _exit.Kind == MapExitKind.Top;
            float remaining = top ? delta.y : dx;
            if (remaining < _best - 0.1f)
            {
                _best = remaining;
                _deadline = Time.time + 2f;
            }
            if (Time.time > _deadline || (_exit && _exit.TryEnter(_motor)))
            {
                Stop();
                return;
            }
            if (top)
            {
                if (!_motor.IsFlying) _motor.QueueJump();
                _motor.AutoMove = Vector2.up;
                return;
            }

            bool climb = delta.y > 0.85f && dx < 1.5f && !_jumped;
            if (!_exit && dx < 0.07f && !climb) { Stop(); return; }
            bool stuck = dx > 0.35f && _motor.IsGrounded && Mathf.Abs(_motor.Velocity.x) < 0.3f;
            _blocked = stuck ? _blocked + Time.deltaTime : 0f;
            if (_motor.IsGrounded && (climb || _blocked > 0.18f))
            {
                _jumped = true;
                _blocked = 0;
                _motor.QueueJump();
            }
            _motor.AutoMove = Vector2.right * Mathf.Clamp(delta.x * 1.6f, -1f, 1f);
        }
    }
}
