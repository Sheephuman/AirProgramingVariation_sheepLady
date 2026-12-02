using AirProgramingVariation.Characters;
using AirProgramingVariation.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.Method
{
    internal class CallEjaculation
    {
        private readonly IInjectionSperm _Injection;



        public CallEjaculation(IInjectionSperm injectionSperm)
        {
            _Injection = injectionSperm ?? throw new ArgumentNullException(nameof(injectionSperm));


            //こんな感じ？
        }

        public Sperm Ejaculate(Character characters)
        {

            return _Injection.GeneticCodeEjaculation(characters);
        }


    }
}
