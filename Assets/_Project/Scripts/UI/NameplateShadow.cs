using UnityEngine;

namespace MaPhap.UI
{
    // Đồng bộ cả tên đổi lúc hồi sinh và số lượt ở cọc tập.
    internal sealed class NameplateShadow : MonoBehaviour
    {
        [SerializeField] private TextMesh _source, _shade;
        private Camera _camera;
        private string _previous;
        private float _lastPixel;
        private Vector3 _lastScale;

        private void OnEnable() => _camera = Camera.main;

        internal void Bind(TextMesh source)
        {
            _source = source;
            var go = new GameObject("Bóng chữ");
            go.transform.SetParent(source.transform,false);
            _shade = go.AddComponent<TextMesh>();
            _shade.color = GameUiTheme.Underlay;
            _shade.font = source.font;
            _shade.fontSize = source.fontSize;
            var renderer = go.GetComponent<MeshRenderer>();
            var face = source.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = face.sharedMaterial;
            renderer.sortingLayerID = face.sortingLayerID;
            renderer.sortingOrder = face.sortingOrder-1;
            LateUpdate();
        }

        private void LateUpdate()
        {
            if (!_source || !_shade) return;
            if (_previous != _source.text) _shade.text = _previous = _source.text;
            if (_shade.characterSize != _source.characterSize) _shade.characterSize = _source.characterSize;
            if (_shade.anchor != _source.anchor) _shade.anchor = _source.anchor;
            if (_shade.alignment != _source.alignment) _shade.alignment = _source.alignment;
            float pixel = _camera && _camera.orthographic && _camera.pixelHeight > 0
                ? 2 * _camera.orthographicSize / _camera.pixelHeight : 1f / 32;
            if (pixel == _lastPixel && transform.lossyScale == _lastScale) return;
            _lastPixel = pixel;
            _lastScale = transform.lossyScale;
            _shade.transform.localPosition = transform.InverseTransformVector(new Vector3(pixel,-pixel,0));
        }
    }
}
