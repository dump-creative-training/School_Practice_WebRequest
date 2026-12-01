using UnityEngine;
namespace Prac
{
    public static class CharacterService
    {
        public static string GetCharacterIconPath(int id) => $"Characters/character_{id:D3}";

        public static Vector2 GetIconOffsetPosition(int id) => new Vector2(0, GetIconOffset(id));
        private static int GetIconOffset(int id)
        {
            return id switch
            {
                3 => 15,
                4 => 15,
                5 => 5,
                6 => 5,
                7 => 0,
                8 => 50,
                9 => 90,
                _ => 30
            };
        }
    }
}