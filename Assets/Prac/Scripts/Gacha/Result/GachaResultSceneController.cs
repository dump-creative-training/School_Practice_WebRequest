using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Prac.Gacha.Result
{
    public class GachaResultSceneController : MonoBehaviour
    {
        [SerializeField] private GameObject[] multiActiveObjects;
        [SerializeField] private CharacterIcon[] icons;

        [SerializeField] private Button okButton;

        private void Start()
        {
            okButton.onClick.AddListener(() => SceneManager.Instance.LoadScene("GachaTop"));
            foreach (CharacterIcon icon in icons) icon.gameObject.SetActive(false);
            if (SceneManager.Instance.CurrentSceneData is GachaResultSceneData sceneData)
            {
                int count = Mathf.Min(icons.Length, sceneData.Results.Length);
                bool isMulti = count > 1;
                foreach (GameObject obj in multiActiveObjects) obj.SetActive(isMulti);
                for (int i = 0; i < count; i++)
                {
                    icons[i].SetCharacterId(sceneData.Results[i]);
                    icons[i].gameObject.SetActive(true);
                }
            }
        }
    }
}