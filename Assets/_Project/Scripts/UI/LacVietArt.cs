using MaPhap.Player;
using UnityEngine;
using UnityEngine.UI;

namespace MaPhap.UI
{
    internal sealed class LacVietArt : ScriptableObject
    {
        [SerializeField] private Sprite _frame, _normal, _hover, _pressed;
        [SerializeField] private Sprite[] _scenery;
        [SerializeField] private Sprite _lantern, _spark, _crest, _title;
        [SerializeField] private PlayerAnimationSet _hero;

        internal Sprite[] Scenery => _scenery;
        internal Sprite Lantern => _lantern;
        internal Sprite Spark => _spark;
        internal Sprite Crest => _crest;
        internal Sprite Title => _title;
        internal PlayerAnimationSet.Clip Idle => _hero.Equipped.Get(PlayerAnim.Idle);

        internal void Frame(Image image, float scale = 1)
        {
            Slice(image, _frame, scale);
        }

        private static void Slice(Image image, Sprite sprite, float scale)
        {
            image.color = Color.white;
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 100f / (sprite.pixelsPerUnit * scale);
        }

        internal Button Plaque(Transform parent, string id, string text, float x, float y,
            float width, float height, UnityEngine.Events.UnityAction callback)
        {
            var button = OriginUi.Action(parent, id, text, x, y, width, height, Color.white, callback);
            Slice(button.image, _normal, height / 32);
            button.navigation = new Navigation { mode = Navigation.Mode.Automatic };
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = _hover, selectedSprite = _hover, pressedSprite = _pressed
            };
            var label = button.GetComponentInChildren<Text>();
            label.rectTransform.sizeDelta = new Vector2(width - height * 1.82f, height - 14);
            GameUiTheme.Style(label,height >= 64 ? GameUiTheme.Heading : GameUiTheme.Body,GameUiTheme.Ivory);
            return button;
        }
    }
}
