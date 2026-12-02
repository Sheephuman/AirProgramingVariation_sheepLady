using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.Assets
{
    public abstract class Food<T>
    {
        protected abstract T CreateFood();

    }
}
