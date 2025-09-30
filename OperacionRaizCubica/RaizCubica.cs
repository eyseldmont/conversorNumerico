using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Interfaces;
using System;

namespace OperacionRaizCubica
{
    public class RaizCubica : IOperation
    {
        public string Name => "Raíz cúbica";
        public int Arity => 1;

        public double Operate(params double[] args)
        {
            return Math.Cbrt(args[0]);
        }
    }
}
