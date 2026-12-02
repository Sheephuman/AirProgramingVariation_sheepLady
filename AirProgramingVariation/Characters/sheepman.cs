using AirProgramingVariation.Attribute;
using AirProgramingVariation.Implements;
using AirProgramingVariation.Interface;
using Microsoft.WindowsAppSDK.Runtime.Packages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AirProgramingVariation.Characters
{
   /// <summary>
   /// どう思いますか？
   /// </summary>
    internal class Sheepman : IInjectionSperm
    {
       internal string sex { get; set; } = new Gender().mail;

        internal string name = "Yamasaki Safoak";

        internal Sperm? PersonalGenetic { get; set; }

     

        public Sperm GeneticCodeEjaculation(Character characters)
        {
            SHA256 sha1 = SHA256.Create();
            byte[]? source = Encoding.UTF8.GetBytes(characters.sheepman.name);
            characters.sheepman.PersonalGenetic!.GeneticCode = source;

            ///こんな感じ？
            return characters.sheepman.PersonalGenetic;
        }
    }
}
