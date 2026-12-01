using System.Threading.Tasks;
using Core;
using Prac.Network;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Prac.Title
{
    public class TitleSceneController : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private NewVersionPanel newVersionPanel;

        private void Start()
        {
            newVersionPanel.Initialize();
            startButton.onClick.AddListener(() => _ = MoveToHomeAsync());
        }

        private async Task MoveToHomeAsync()
        {
            AppInfo appInfo = await GetAppInfoAsync();
            if (appInfo.ActiveAppVersion != Application.version)
            {
                newVersionPanel.Show();
                return;
            }
            SceneManager.Instance.LoadScene("Home");

        }

        private async Task<AppInfo> GetAppInfoAsync()
        {
            using UnityWebRequest req = UnityWebRequest.Get("https://sample-api.creativetraining.jp/api/app");
            UnityWebRequestAsyncOperation op = req.SendWebRequest();
            while (!op.isDone)
            {
                await Task.Yield();
            }

            if (req.result != UnityWebRequest.Result.Success) return null;
            string json = req.downloadHandler.text;
            return JsonUtility.FromJson<AppInfo>(json);
        }
    }
}