using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Prac.Title
{
    public class TitleSceneController : MonoBehaviour
    {
        [SerializeField] private Button startButton;

        private void Start()
        {
            startButton.onClick.AddListener(MoveToHome);
        }

        private void MoveToHome()
        {
            SceneManager.Instance.LoadScene("Home");
        }
    }
}