using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Interfaces;

namespace OperacionSuma
{
    public class Suma : IOperation
    {
        public string Name => "Suma";
        public int Arity => 2;

        public double Operate(params double[] args)
        {
            return args[0] + args[1];
        }
    }
}
