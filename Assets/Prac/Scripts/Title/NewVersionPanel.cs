using UnityEngine;
using UnityEngine.UI;

public class NewVersionPanel : MonoBehaviour
{
    [SerializeField] private Button okButton;

    public void Initialize()
    {
        gameObject.SetActive(false);
        okButton.onClick.AddListener(() => gameObject.SetActive(false));
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
}
