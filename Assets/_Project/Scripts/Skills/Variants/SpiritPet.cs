using System;
using MaPhap.Combat;
using MaPhap.Player;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Linh thú của hệ Triệu Hoán: bay theo chủ, tự đánh con chủ đang chọn (hoặc con gần chủ nhất), hết giờ hay hết máu thì biến mất.</summary>
    public class SpiritPet : MonoBehaviour
    {
        private const float Speed = 9f, SeekRange = 7f, AttackReach = 1.2f;

        private Damageable _owner;
        private PlayerFocus _focus;
        private PlayerMotor2D _motor;
        private World.ContractPet _companion;
        private SpriteRenderer _renderer;
        private Action<Damageable> _attack;
        private Action _gone;
        private float _until, _interval, _nextAttack;
        private bool _ended;

        public Damageable Body { get; private set; }

        public static SpiritPet Spawn(Damageable owner, PlayerFocus focus, Sprite sprite, long hp, float duration, float interval,
            Action<Damageable> attack, Action gone)
        {
            var go = new GameObject("SpiritPet");
            if (owner.gameObject.scene != go.scene) UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, owner.gameObject.scene);
            go.transform.position = owner.transform.position + new Vector3(0f, 1.2f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 11;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;
            var stats = go.AddComponent<CharacterStatsComponent>();
            stats.Stats.ResetBase(new StatSettings { BaseHp = hp });
            var body = go.AddComponent<Damageable>();
            body.Setup(stats, sr);
            body.Friendly = true;
            go.AddComponent<StatusEffects>();
            var pet = go.AddComponent<SpiritPet>();
            pet._owner = owner;
            pet._focus = focus;
            pet._motor = owner.GetComponent<PlayerMotor2D>();
            pet._companion = owner.GetComponent<World.ContractPet>();
            pet._renderer = sr;
            pet._attack = attack;
            pet._gone = gone;
            pet._until = Time.time + duration;
            pet._interval = interval;
            pet._nextAttack = Time.time + interval;
            pet.Body = body;
            return pet;
        }

        private Placeholder.FoxArt _form;
        private float _lastHit = float.NegativeInfinity;

        internal void ShowForm(Placeholder.FoxArt form)
        {
            _form = form;
            _renderer.sprite = form.Pose(Time.time, float.PositiveInfinity);
        }

        internal void Dismiss()
        {
            if (_ended) return;
            _ended = true;
            _gone?.Invoke();
            Destroy(gameObject);
        }

        private void Update()
        {
            if (_ended) return;
            if (_owner == null || _owner.Stats.IsDead || Body.Stats.IsDead || Time.time >= _until)
            {
                Dismiss();
                return;
            }

            Vector2 at = transform.position, home = _owner.transform.position;
            Damageable target = FindTarget(home);
            // Pet khế ước theo sau, hồ ly giữ phía trước khi cả hai cùng có mặt.
            float offset = _companion && _companion.Active && _motor ? (_motor.FacingRight ? 1.46f : -1.46f) : -.8f;
            Vector2 goal = target != null
                ? (Vector2)target.transform.position + new Vector2(home.x < target.transform.position.x ? -0.8f : 0.8f, 0.3f)
                : home + new Vector2(offset, 1.1f + 0.1f * Mathf.Sin(Time.time * 3f));
            if (Vector2.Distance(at, home) > SeekRange * 2f) at = home; // chủ đi quá xa thì về ngay
            at = Vector2.MoveTowards(at, goal, Speed * Time.deltaTime);
            transform.position = at;
            float look = target != null ? target.transform.position.x - at.x : home.x - at.x;
            if (Mathf.Abs(look) > 0.1f) _renderer.flipX = look < 0f;

            if (target != null && Time.time >= _nextAttack && Vector2.Distance(at, target.transform.position) <= AttackReach)
            {
                _nextAttack += _interval;
                if (_nextAttack < Time.time) _nextAttack = Time.time + _interval;
                _lastHit = Time.time;
                _attack(target);
            }
            if (_form != null) _renderer.sprite = _form.Pose(Time.time, Time.time - _lastHit);
        }

        private Damageable FindTarget(Vector2 home)
        {
            Damageable focused = _focus != null && _focus.Current != null ? _focus.Current.Damageable : null;
            if (SkillTargets.IsFoe(focused) && Vector2.Distance(home, focused.transform.position) <= SeekRange) return focused;
            return _focus != null && _focus.Chosen != null ? null : SkillTargets.Nearest(home, SeekRange, source: this);
        }
    }
}
