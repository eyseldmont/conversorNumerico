using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Interfaces;
using System;

namespace ConversorHexadecimal
{
    public class Hexadecimal : IBaseConverter
    {
        public string Name => "Hexadecimal";

        public double ToDecimal(string value)
        {
            return Convert.ToInt32(value, 16);
        }

        public string FromDecimal(double value)
        {
            return Convert.ToString((int)value, 16).ToUpper();
        }
    }
}

