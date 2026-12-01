using System.Threading.Tasks;
using Core;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Prac.CharacterList
{
    public class CharacterListSceneController : MonoBehaviour
    {
        [SerializeField] private Button backButton;
        [SerializeField] private CharacterIcon iconPrefab;
        [SerializeField] private Transform listParent;

        private async Task Start()
        {
            backButton.onClick.AddListener(() => SceneManager.Instance.LoadScene("Home"));

            Network.CharacterList list = await GetCharacterListAsync(2);
            MakeList(list.CharacterIds);
        }

        private async Task<Network.CharacterList> GetCharacterListAsync(int userId)
        {
            using UnityWebRequest req = UnityWebRequest.Get("https://sample-api.creativetraining.jp/api/characters?userId=" + userId);
            UnityWebRequestAsyncOperation op = req.SendWebRequest();

            while (!op.isDone)
            {
                await Task.Yield();
            }

            if (req.result != UnityWebRequest.Result.Success) return null;
            string json = req.downloadHandler.text;
            return JsonUtility.FromJson<Network.CharacterList>(json);
        }

        private void MakeList(int[] characterIds)
        {
            foreach (int id in characterIds)
            {
                CharacterIcon icon = Instantiate(iconPrefab, listParent);
                icon.SetCharacterId(id);
            }
        }
    }
}