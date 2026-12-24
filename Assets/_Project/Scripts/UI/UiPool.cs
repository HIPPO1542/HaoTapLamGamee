using System;
using System.Collections.Generic;
using UnityEngine;

namespace MaPhap.UI
{
    // A pass leases a prefix. Unused rows stay attached to their owner for the next pass.
    public sealed class UiPool<T> where T : class
    {
        private readonly List<T> _items = new();
        private int _used;
        public int Count => _items.Count;
        public T Take(Func<T> create)
        {
            if (_used == Count) _items.Add(create());
            return _items[_used++];
        }
        public void Reset(Action<T> release)
        {
            for (int i=0; i<_used; i++) release(_items[i]);
            _used = 0;
        }
    }

    // Scopes are local to a window. Nested passes (e.g. the merchant's bag) own separate rows.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class UiPass : IDisposable
    {
        [ThreadStatic] private static UiPass _current;
        private UiPass _previous;
        private readonly Dictionary<(Transform,string),UiPool<RectTransform>> _pools = new();
        public UiPass Begin()
        {
            _previous = _current;
            _current = this;
            foreach (var pool in _pools.Values) pool.Reset(Hide);
            return this;
        }
        private static void Hide(RectTransform r) { if (r) r.gameObject.SetActive(false); }
        public void Dispose() { _current = _previous; _previous = null; }

        public static RectTransform View(Transform parent,string id)
        {
            RectTransform Create()
            {
                var r = new GameObject(id,typeof(RectTransform)).GetComponent<RectTransform>();
                r.SetParent(parent,false);
                return r;
            }
            if (_current == null) return Create();
            var key = (parent,id);
            if (!_current._pools.TryGetValue(key,out var pool))
                _current._pools.Add(key,pool=new UiPool<RectTransform>());
            var view = pool.Take(Create);
            view.name = id;
            view.pivot = view.anchorMin = view.anchorMax = Vector2.one * .5f;
            view.SetAsLastSibling();
            view.gameObject.SetActive(true);
            return view;
        }
    }
}
