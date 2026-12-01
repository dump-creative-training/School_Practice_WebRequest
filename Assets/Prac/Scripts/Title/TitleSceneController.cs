using Core;
using UnityEngine;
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
            startButton.onClick.AddListener(MoveToHome);
        }

        private void MoveToHome()
        {
            SceneManager.Instance.LoadScene("Home");
        }
    }
}