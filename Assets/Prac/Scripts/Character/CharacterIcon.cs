using UnityEngine;
using UnityEngine.UI;
using Core;

namespace Prac
{
    public class CharacterIcon : MonoBehaviour
    {
        [SerializeField] private Image characterImage;

        public void SetCharacterId(int id)
        {
            if (characterImage == null) return;
            Sprite sprite = ResourceManager.Instance.Load<Sprite>(CharacterService.GetCharacterIconPath(id));
            characterImage.sprite = sprite;
            characterImage.rectTransform.anchoredPosition = CharacterService.GetIconOffsetPosition(id);
        }
    }
}