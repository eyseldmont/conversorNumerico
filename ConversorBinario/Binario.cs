using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Interfaces;
using System;

namespace ConversorBinario
{
    public class Binario : IBaseConverter
    {
        public string Name => "Binario";

        public double ToDecimal(string value)
        {
            return Convert.ToInt32(value, 2);
        }

        public string FromDecimal(double value)
        {
            return Convert.ToString((int)value, 2);
        }
    }
}