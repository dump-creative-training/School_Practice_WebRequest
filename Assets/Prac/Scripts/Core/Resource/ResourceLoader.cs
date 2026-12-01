using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public class ResourceLoader
    {
        private Dictionary<string, Object> resourceCache = new Dictionary<string, Object>();

        public T Load<T>(string path) where T : Object
        {
            if (resourceCache.ContainsKey(path))
            {
                Object cached = resourceCache[path];
                if (cached is T typedCache) return typedCache;

                Debug.LogWarning($"型の不一致: '{path}' は {cached.GetType().Name} としてキャッシュされていますが、{typeof(T).Name} として要求されました");
                return null;
            }

            T resource = Resources.Load<T>(path);
            if (resource == null)
            {
                Debug.LogWarning($"リソースが見つかりません: Resources/{path}");
                return null;
            }
            resourceCache[path] = resource;
            return resource;
        }

        public void ClearCache()
        {
            resourceCache.Clear();
        }
    }
}