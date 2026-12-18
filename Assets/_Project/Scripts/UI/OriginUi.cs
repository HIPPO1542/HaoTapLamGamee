using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MaPhap.UI
{
    // Tọa độ tương đối với tâm khung, trục y hướng lên.
    internal static class OriginUi
    {
        public static Color Ink => new Color32(30, 29, 38, 255);
        public static Color Night => new Color32(28, 39, 49, 250);
        public static Color Paper => new Color32(255, 239, 195, 255);
        public static Color Amber => new Color32(255, 198, 87, 255);
        public static Color Mint => new Color32(127, 226, 190, 255);

        public static RectTransform CanvasRoot(string id, int order)
        {
            var root = new GameObject(id, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scale = root.GetComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution = new Vector2(1280, 720);
            scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return (RectTransform)root.transform;
        }

        private static RectTransform At(Transform parent, string id, float x, float y, float w, float h)
        {
            var rect = new GameObject(id, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.sizeDelta = new Vector2(w, h);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        public static Image Box(Transform parent, string id, float x, float y, float w, float h, Color color, Sprite sprite = null)
        {
            var image = At(parent, id, x, y, w, h).gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            image.color = color;
            image.sprite = sprite;
            return image;
        }

        public static Text Label(Transform parent, string value, float x, float y, float w, float h,
            int size, Color color, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var label = At(parent, "Label", x, y, w, h).gameObject.AddComponent<Text>();
            label.raycastTarget = false;
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = size;
            label.fontStyle = FontStyle.Bold;
            label.color = color;
            label.alignment = align;
            label.text = value;
            label.supportRichText = false;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 12;
            label.resizeTextMaxSize = size;
            return label;
        }

        public static Button Action(Transform parent, string id, string caption, float x, float y,
            float width, float height, Color color, UnityAction click)
        {
            Image face = Box(parent, id, x, y, width, height, color);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(click);
            Box(face.transform, "Edge", 0, -height / 2 + 2, width, 4, new Color(0,0,0,0.22f));
            Label(face.transform, caption, 0, 1, width - 12, height - 6, 19, Ink);
            return button;
        }
    }
}
