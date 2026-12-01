using System.Linq;
using Core;
using UnityEngine;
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
            oneButton.onClick.AddListener(() => Run(1));
            tenButton.onClick.AddListener(() => Run(10));
            backButton.onClick.AddListener(() => SceneManager.Instance.LoadScene("Home"));
        }

        private void Run(int lotteryNum)
        {
            int[] results = Lottery(lotteryNum);
            GachaResultSceneData sceneData = new GachaResultSceneData(results);
            SceneManager.Instance.LoadScene("GachaResult", sceneData);
        }

        private int[] Lottery(int lotteryNum)
        {
            int[] dummyResult = { 1, 2, 3, 4, 5, 6, 7, 1, 2, 3 };
            return dummyResult.Take(lotteryNum).ToArray();
        }
    }
}