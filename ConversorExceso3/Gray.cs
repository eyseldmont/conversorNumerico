using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Interfaces;
using System;

namespace ConversorExceso3
{
    public class Exceso3 : IBaseConverter
    {
        public string Name => "Exceso-3";

        public double ToDecimal(string value)
        {
            // Cada dígito en exceso-3: resta 3
            int result = 0;
            foreach (char c in value)
            {
                result = result * 10 + ((c - '0') - 3);
            }
            return result;
        }

        public string FromDecimal(double value)
        {
            int num = (int)value;
            string result = "";
            foreach (char c in num.ToString())
            {
                result += (char)((c - '0') + 3 + '0');
            }
            return result;
        }
    }
}
