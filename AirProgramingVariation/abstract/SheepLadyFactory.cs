using AirProgramingVariation.Characters;

namespace AirProgramingVariation.@abstract
{
    public class SheepLadyFactory :Factory<SheepLady>
    {
        public  SheepLady CreateInstance()
        {
            return Create();
        }

        protected override SheepLady Create()
        {
            return new SheepLady();
        }
    }
}