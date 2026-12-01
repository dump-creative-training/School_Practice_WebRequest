using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Prac.CharacterList
{
    public class CharacterListSceneController : MonoBehaviour
    {
        [SerializeField] private Button backButton;
        [SerializeField] private CharacterIcon iconPrefab;
        [SerializeField] private Transform listParent;

        private void Start()
        {
            backButton.onClick.AddListener(() => SceneManager.Instance.LoadScene("Home"));

            int[] dummyIds = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 1, 2, 3, 4, 5 };
            MakeList(dummyIds);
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