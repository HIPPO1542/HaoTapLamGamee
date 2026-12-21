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
        private bool _walking, _hasExit, _airPoint, _requestedFlight, _climbing;
        private float _wallX, _highest, _takeoffStep;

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
            Vector2 floor = _exit ? (Vector2)_exit.transform.position : FloorAt(point);
            bool top = _exit && _exit.Kind == MapExitKind.Top;
            _airPoint = top || (!_exit && point.y > floor.y + 0.75f);
            _goal = _airPoint && !top ? point : floor;
            if (top) _goal.x = _motor.transform.position.x;
            _walking = true;
            _requestedFlight = _climbing = false;
            _jump = _motor.JumpSequence;
            _blocked = 0;
            _best = float.PositiveInfinity;
            Tick();
        }

        private Vector2 FloorAt(Vector2 point)
        {
            // Lấy mặt đất hoặc mái gần nhất ngay dưới con trỏ.
            foreach (var hit in Physics2D.RaycastAll(point + Vector2.up * 0.75f, Vector2.down, 64f))
                if (!hit.collider.isTrigger && !hit.rigidbody && hit.fraction > 0 && hit.normal.y > 0.65f)
                    return hit.point + Vector2.up * 0.8f;
            // Bấm sâu dưới đất không biến thành lệnh bay khi đường đi xuống dốc.
            return new Vector2(point.x, Mathf.Min(point.y, _motor.transform.position.y));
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
            float remaining = _airPoint ? delta.magnitude : dx;
            if (remaining < _best - 0.08f)
            {
                _best = remaining;
                _deadline = Time.time + 2f;
            }
            if (Time.time > _deadline || (_exit && _exit.TryEnter(_motor)))
            {
                Stop();
                return;
            }

            // Chỉ leo khi bị chặn ngang, kể cả đang bay tới một điểm sau vách.
            bool stuck = dx > 0.25f && Mathf.Abs(_motor.AutoMove.x) > 0.2f &&
                Mathf.Abs(_motor.Velocity.x) < 0.3f;
            _blocked = stuck ? _blocked + Time.deltaTime : 0f;
            if (!_climbing && _blocked > 0.12f)
            {
                _climbing = true;
                _wallX = _motor.transform.position.x;
                _highest = _motor.transform.position.y;
            }
            if (_climbing)
            {
                if (_motor.transform.position.y > _highest + 0.2f)
                {
                    _highest = _motor.transform.position.y;
                    _deadline = Time.time + 2f;
                }
                if (Mathf.Abs(_motor.transform.position.x - _wallX) < 0.9f && dx > 0.1f)
                {
                    Fly(new Vector2(Mathf.Sign(delta.x) * 0.65f, 1f));
                    return;
                }
                _climbing = false;
                _blocked = 0;
                _best = float.PositiveInfinity;
            }

            if (top) { Fly(Vector2.up); return; }
            if (_airPoint)
            {
                if (remaining < 0.12f && _motor.Velocity.magnitude < 1.6f) { Stop(); return; }
                Fly(delta * 0.42f);
                return;
            }

            // Đích trên bục cao. Khi qua mép, thả xuống để tiếp tục chạy.
            if (delta.y > 0.9f && dx < 1.6f && (!_exit || _exit.Kind == MapExitKind.Door))
            {
                Fly(new Vector2(delta.x, delta.y + 0.25f));
                return;
            }
            if (_motor.IsFlying) _motor.SetFlying(false);
            _requestedFlight = false;
            if (!_exit && dx < 0.07f) { Stop(); return; }
            _motor.AutoMove = Vector2.right * Mathf.Clamp(delta.x * 1.6f, -1f, 1f);
        }

        private void Fly(Vector2 direction)
        {
            // Dùng hai nhịp nhảy của motor để kiểm tra KI và khống chế như điều khiển tay.
            if (!_motor.IsFlying)
            {
                if (_requestedFlight)
                {
                    if (Time.fixedTime != _takeoffStep) Stop();
                    return;
                }
                _takeoffStep = Time.fixedTime;
                _motor.QueueJump();
                _requestedFlight = !_motor.IsGrounded;
            }
            else _requestedFlight = true;
            _motor.AutoMove = Vector2.ClampMagnitude(direction, 1f);
        }
    }
}
