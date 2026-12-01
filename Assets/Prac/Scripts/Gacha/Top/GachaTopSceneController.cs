using System.Threading.Tasks;
using Core;
using Prac.Network;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Prac.Gacha.Top
{
    public class GachaTopSceneController : MonoBehaviour
    {
        [SerializeField] private Button oneButton;
        [SerializeField] private Button tenButton;
        [SerializeField] private Button backButton;

        private void Start()
        {
            oneButton.onClick.AddListener(() => _ = RunAsync(1));
            tenButton.onClick.AddListener(() => _ = RunAsync(10));
            backButton.onClick.AddListener(() => SceneManager.Instance.LoadScene("Home"));
        }

        private async Task RunAsync(int lotteryNum)
        {
            GachaResult result = await LotteryAsync(lotteryNum);
            GachaResultSceneData sceneData = new GachaResultSceneData(result.Results);
            SceneManager.Instance.LoadScene("GachaResult", sceneData);
        }

        private async Task<GachaResult> LotteryAsync(int lotteryNum)
        {
            string body = JsonUtility.ToJson(new GachaRequest { Count = lotteryNum });
            using UnityWebRequest req = UnityWebRequest.Post("https://sample-api.creativetraining.jp/api/gacha", body, "application/json");
            UnityWebRequestAsyncOperation op = req.SendWebRequest();

            while (!op.isDone)
            {
                await Task.Yield();
            }

            if (req.result != UnityWebRequest.Result.Success) return null;
            string json = req.downloadHandler.text;
            return JsonUtility.FromJson<GachaResult>(json);
        }
    }
}