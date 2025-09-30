using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Interfaces;
using System;

namespace ConversorDecimal
{
    public class DecimalConverter : IBaseConverter
    {
        public string Name => "Decimal";

        public double ToDecimal(string value)
        {
            return double.Parse(value);
        }

        public string FromDecimal(double value)
        {
            return value.ToString();
        }
    }
}
