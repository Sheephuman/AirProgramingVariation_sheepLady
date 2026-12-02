using AirProgramingVariation.@abstract;
using AirProgramingVariation.Assets;
using AirProgramingVariation.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.Implements
{
    internal class SheepOfficer : ISLadyOfficer
    {

        

        public Excrement EatingGrass(Grass deliciousGrass)
        {
            ///MessageBox.Show("草を食べました");
            return new Excrement();　//排泄
        }

        public Behavior Walking()
        {
            Behavior behavior = CrateBehavior();

            return behavior;
        }

        protected virtual Behavior CrateBehavior()
        {
            return new Behavior();


        }
    }
}
