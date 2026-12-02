using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.@abstract
{
    public abstract class Factory<T>
    {
        protected abstract T Create();
    }
    
    
}
