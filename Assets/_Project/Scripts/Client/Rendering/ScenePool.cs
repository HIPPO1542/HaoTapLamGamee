using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MaPhap.Core
{
    // Chỉ giữ các đối tượng tạm trong scene đã tạo chúng. Không giữ nhân vật qua cổng.
    internal sealed class ScenePool<T> where T : Component
    {
        private readonly Stack<T> _spares = new();
        private readonly int _limit;

        internal ScenePool(int limit)
        {
            _limit = limit;
            SceneManager.sceneUnloaded += OnUnload;
        }

        private void OnUnload(Scene scene)
        {
            // Các scene chơi thay thế nhau, Unity tự hủy những GameObject cũ.
            if (_spares.Count > 0 && !_spares.Peek()) _spares.Clear();
        }

        internal T Rent(string name)
        {
            while (_spares.TryPop(out var item))
            {
                if (!item) continue;
                var go = item.gameObject;
                if (go.scene != SceneManager.GetActiveScene())
                {
                    Object.Destroy(go);
                    continue;
                }
                go.name = name;
                go.SetActive(true);
                return item;
            }
            return new GameObject(name).AddComponent<T>();
        }

        internal void Return(T item)
        {
            if (_spares.Count >= _limit)
            {
                Object.Destroy(item.gameObject);
                return;
            }
            item.gameObject.SetActive(false);
            _spares.Push(item);
        }
    }
}
