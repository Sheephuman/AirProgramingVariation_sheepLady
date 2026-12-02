using AirProgramingVariation.Characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.@abstract
{
    public class SheepFactory:Factory<Sheep>
    {
        public Sheep CreateInstance()
        {
            return Create();
        }


        protected override Sheep Create()
        {
            return new Sheep();
        }

    }


}
