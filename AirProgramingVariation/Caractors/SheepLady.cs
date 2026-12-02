using AirProgramingVariation.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.Caractors
{
    public  class SheepLady :Sheep
    {
        public string sheeplady = nameof(sheeplady);

       public Sheep? materialSheep { get; set; } = null;
        public Sextial? sextial { get; set; } = null;
    }
}
