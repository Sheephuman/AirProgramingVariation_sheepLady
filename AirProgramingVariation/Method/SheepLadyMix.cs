using AirProgramingVariation.@abstract;
using AirProgramingVariation.Caractors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.Method
{
    public static class SheepLadyMix
    {
        public static SheepLady ToSheepLadyMixer(this Sheep sorceSheep)
        {
           

            var factory = new SheepLadyFactory();
        

           var ResultLady =  factory.CreateInstance();

            ResultLady.materialSheep = ResultLady;

            return ResultLady;
        }

    }
}
