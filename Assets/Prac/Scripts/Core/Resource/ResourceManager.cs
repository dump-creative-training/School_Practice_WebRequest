using UnityEngine;

namespace Core
{
    public class ResourceManager
    {
        public static ResourceManager Instance { get; } = new ResourceManager();
        private ResourceManager() { }

        private const string PrefabPath = "Prefabs/";
        private ResourceLoader resourceLoader = new ResourceLoader();


        public T Instantiate<T>(string path, Transform parent = null) where T : Object
        {
            T prefab = Load<T>(PrefabPath + path);
            if (prefab == null) return null;

            T instance = Object.Instantiate(prefab, parent);
            return instance;
        }

        public T Load<T>(string path) where T : Object
        {
            return resourceLoader.Load<T>(path);
        }

        public void ClearCache()
        {
            resourceLoader.ClearCache();
        }
    }
}