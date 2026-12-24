using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MaPhap.UI
{
    // Tọa độ tương đối với tâm khung, trục y hướng lên.
    internal static class OriginUi
    {
        public static Color Ink => GameUiTheme.Ink;
        public static Color Night => GameUiTheme.Wood;
        public static Color Paper => GameUiTheme.Paper;
        public static Color Amber => GameUiTheme.Gold;
        public static Color Mint => GameUiTheme.Jade;

        public static RectTransform CanvasRoot(string id, int order)
        {
            var root = new GameObject(id, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            canvas.pixelPerfect = true;
            GameUiTheme.Scale(root.GetComponent<CanvasScaler>());
            return (RectTransform)root.transform;
        }

        private static RectTransform At(Transform parent, string id, float x, float y, float w, float h)
        {
            var rect = UiPass.View(parent,id);
            rect.sizeDelta = new Vector2(w, h);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        public static Image Box(Transform parent, string id, float x, float y, float w, float h, Color color, Sprite sprite = null)
        {
            var view = At(parent,id,x,y,w,h);
            var image = view.GetComponent<Image>() ?? view.gameObject.AddComponent<Image>();
            image.type = Image.Type.Simple;
            image.overrideSprite = null;
            image.raycastTarget = false;
            image.color = color;
            image.sprite = sprite;
            return image;
        }

        public static Text Label(Transform parent, string value, float x, float y, float w, float h,
            int size, Color color, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var view = At(parent,"Label",x,y,w,h);
            var label = view.GetComponent<Text>() ?? view.gameObject.AddComponent<Text>();
            label.raycastTarget = false;
            GameUiTheme.Style(label,size,color,size >= 26);
            label.alignment = align;
            label.text = value;
            label.supportRichText = false;
            return label;
        }

        public static Button Action(Transform parent, string id, string caption, float x, float y,
            float width, float height, Color color, UnityAction click)
        {
            Image face = Box(parent, id, x, y, width, height, color);
            face.raycastTarget = true;
            var button = face.GetComponent<Button>() ?? face.gameObject.AddComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.interactable = true;
            button.targetGraphic = face;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(click);
            GameUiTheme.Bevel(button,color == Paper ? GameUiTheme.Normal : GameUiTheme.Active);
            Label(face.transform, caption, 0, 1, width - 12, height - 6, 19, Ink);
            return button;
        }
    }
}
