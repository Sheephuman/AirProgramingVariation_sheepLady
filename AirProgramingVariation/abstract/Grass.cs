using AirProgramingVariation.Assets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.@abstract
{
    public class Grass:Food<Grass>
{
        ///All Women Are Sheeeeeeeeeeeeeeeeeeeeeeeep
        /// <summary>
        /// 
       
        protected override Grass CreateFood()
        {
            ///沼るのであとで 
            var resu = new Grass();
            return new Grass();
        }

}
}
