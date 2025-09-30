using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Interfaces;
using System;

namespace ConversorOctal
{
    public class Octal : IBaseConverter
    {
        public string Name => "Octal";

        public double ToDecimal(string value)
        {
            return Convert.ToInt32(value, 8);
        }

        public string FromDecimal(double value)
        {
            return Convert.ToString((int)value, 8);
        }
    }
}
