using AirProgramingVariation.Caractors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.Characters
{
    internal class Character
    {
        internal Sheepman sheepman { get; set; } = new Sheepman();

        internal Lady lady { get; set; } = new Lady();

        internal SheepLady? sheeplady { get; set; } //Factoryで生成
        internal Sheep sheep { get; set; } = new Sheep();

        internal SheepChild? sheepChild { get; set; } ///まだ産まれていない


    }
}
