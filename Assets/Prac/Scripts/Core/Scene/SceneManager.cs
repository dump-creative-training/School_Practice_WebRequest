using UnityEngine;

namespace Core
{
    public class SceneManager
    {
        public static SceneManager Instance { get; } = new SceneManager();
        private SceneManager() { }

        public ISceneData CurrentSceneData { get; private set; }

        public void LoadScene(string sceneName, ISceneData sceneData = null)
        {
            ResourceManager.Instance.ClearCache();
            CurrentSceneData = sceneData;
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
            Resources.UnloadUnusedAssets();
        }
    }
}