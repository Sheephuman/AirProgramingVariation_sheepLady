using AirProgramingVariation.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.Characters
{
    public  class SheepLady 
    {
        public string sheeplady = nameof(sheeplady);

       public Sheep? materialSheep { get; set; } = null;
        public string? sex { get; set; } = new Gender().female;
    }
}
