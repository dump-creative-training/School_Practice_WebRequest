using Core;

namespace Prac.Gacha
{
    public class GachaResultSceneData : ISceneData
    {
        public int[] Results { get; }

        public GachaResultSceneData(int[] results)
        {
            Results = results;
        }
    }
}