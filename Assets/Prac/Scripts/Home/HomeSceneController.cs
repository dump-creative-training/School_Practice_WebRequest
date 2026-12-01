using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Prac.Home
{
    public class HomeSceneController : MonoBehaviour
    {
        [SerializeField] private Button gachaButton;
        [SerializeField] private Button characterListButton;

        private void Start()
        {
            gachaButton.onClick.AddListener(() => SceneManager.Instance.LoadScene("GachaTop"));
            characterListButton.onClick.AddListener(() => SceneManager.Instance.LoadScene("CharacterList"));
        }
    }
}