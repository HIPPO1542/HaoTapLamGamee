using System;
using MaPhap.Core;
using UnityEngine;

namespace MaPhap.Player
{
    [DisallowMultipleComponent, RequireComponent(typeof(PlayerAnimator)), DefaultExecutionOrder(250)]
    public sealed class CharacterEquipment : MonoBehaviour
    {
        private readonly CharacterPart[] _gear = new CharacterPart[5];
        private readonly CharacterPart[] _overrides = new CharacterPart[5];
        private readonly CharacterPart[] _active = new CharacterPart[5];
        private readonly Placeholder.EquipmentArt _outfit = new();
        private PlayerAnimator _animator;
        private CharacterPartRenderer _renderer;
        private bool _modular;
        private CharacterPart[] _costume, _demo, _demoCostume;
        private CharPose? _preview;
        private bool? _flip;
        private float _previewStart;

        public CharPose CurrentPose { get; private set; }
        public PoseFrame CurrentFrame { get; private set; }
        public int PartId(PartSlot slot) => _active[(int)slot]?.partId ?? -1;

        public bool TryEquip(int itemId)
        {
            var costume = CharacterCatalog.Shared.ResolveCostume(itemId);
            if (costume != null)
            {
                _costume = costume;
                Refresh();
                return true;
            }
            var part = CharacterCatalog.Shared.Resolve(itemId);
            if (part == null) return false;
            _overrides[(int)Enum.Parse<PartSlot>(part.type)] = part;
            Refresh();
            return true;
        }

        public void UnequipCostume()
        {
            _costume = null;
            Refresh();
        }

        public void Unequip(PartSlot slot)
        {
            _overrides[(int)slot] = null;
            Refresh();
        }

        public void SyncInventory(OriginProfile profile)
        {
            _outfit.Sync(profile);
            for (int i = 0; i < 2; i++)
            {
                var slot = i == 0 ? PartSlot.body : PartSlot.leg;
                var part = profile.Inventory.Worn[i]
                    ? CharacterCatalog.Shared.Resolve(OriginBag.GearId(profile.Element, i)) : null;
                _gear[(int)slot] = part?.type == slot.ToString() ? part : null;
            }
            Refresh();
        }

        private void Refresh()
        {
            _modular = _demo != null || _outfit.Active;
            for (int i = 0; i < _active.Length; i++)
            {
                _active[i] = _demoCostume?[i] ?? _demo?[i] ?? _costume?[i] ?? _overrides[i] ?? _gear[i];
                _modular |= _active[i] != null;
            }
            if (_modular)
                for (int i = 0; i < _active.Length; i++)
                    _active[i] ??= CharacterCatalog.Shared.Default((PartSlot)i);
            Render();
        }

        internal void TogglePreviewItem(int itemId)
        {
            if (_demo == null) return;
            var costume = CharacterCatalog.Shared.ResolveCostume(itemId);
            if (costume != null)
            {
                _demoCostume = _demoCostume == costume ? null : costume;
                Refresh();
                return;
            }
            var part = CharacterCatalog.Shared.Resolve(itemId);
            if (part == null) return;
            int index = (int)Enum.Parse<PartSlot>(part.type);
            _demo[index] = _demo[index] == null ? part : null;
            Refresh();
        }

        internal void Preview(bool enabled, CharPose? pose, bool? flip)
        {
            if (_preview != pose) _previewStart = Time.time;
            if (enabled) _demo ??= new CharacterPart[_active.Length];
            else _demo = _demoCostume = null;
            _preview = pose;
            _flip = flip;
            Refresh();
        }

        private void OnEnable()
        {
            _animator = GetComponent<PlayerAnimator>();
            Render();
        }

        private void LateUpdate()
        {
            if (_modular) Render();
        }

        private void Render()
        {
            if (!_modular || !isActiveAndEnabled || !_animator || !_animator.Visual)
            {
                _renderer?.Hide();
                return;
            }
            _renderer ??= new CharacterPartRenderer(_animator.Visual);
            CharPose pose = _preview.GetValueOrDefault();
            CurrentFrame = _preview.HasValue ? CharPoseController.Sample(pose, Time.time - _previewStart)
                : CharPoseController.Live(_animator, out pose);
            CurrentPose = pose;
            bool melee = pose is CharPose.ATTACK or CharPose.KICK or CharPose.FINISHER ||
                _animator.Current is PlayerAnim.Punch or PlayerAnim.Kick or PlayerAnim.Finisher;
            bool dressed = _outfit.Active && _demo == null && _costume == null &&
                _overrides[(int)PartSlot.body] == null && _overrides[(int)PartSlot.leg] == null;
            dressed &= _overrides[(int)PartSlot.head] == null && _overrides[(int)PartSlot.hair] == null;
            Sprite body = dressed ? _outfit.Frame(_animator.Visual.sprite, _animator.DisplayScale) : null;
            _renderer.Draw(_active, CurrentFrame, _animator.DisplayScale, _flip ?? _animator.Visual.flipX,
                melee, body);
        }

        private void OnDisable() => _renderer?.Hide();
        private void OnDestroy()
        {
            _outfit.Clear();
            _renderer?.Dispose();
        }
    }
}
