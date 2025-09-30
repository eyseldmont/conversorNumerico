using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Interfaces;
using System;

namespace ConversorGray
{
    public class Gray : IBaseConverter
    {
        public string Name => "Gray";

        // Convierte Gray a decimal
        public double ToDecimal(string value)
        {
            int gray = Convert.ToInt32(value, 2);
            int binary = 0;

            for (; gray != 0; gray >>= 1)
            {
                binary ^= gray;
            }
            return binary;
        }

        // Convierte decimal a Gray
        public string FromDecimal(double value)
        {
            int num = (int)value;
            int gray = num ^ (num >> 1);
            return Convert.ToString(gray, 2);
        }
    }
}
