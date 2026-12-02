using AirProgramingVariation.@abstract;
using AirProgramingVariation.Characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.Method
{
    public static class SheepLadyMix
    {
        public static SheepLady ToSheepLadyMixer(this Sheep sourceSheep)
        {
           

            var factory = new SheepLadyFactory();
        

           var ResultLady =  factory.CreateInstance();

            ResultLady.materialSheep = sourceSheep;
            ///SheepLadyの実体化およびLadyとSheepの結合
            ///どう思いますか？
            ///
            return ResultLady;
        }

        ////肝心のDIはどうした？( 一一;)

    }
}
