using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Interfaces;
using System;

namespace OperacionRaizCuadrada
{
    public class RaizCuadrada : IOperation
    {
        public string Name => "Raíz cuadrada";
        public int Arity => 1;

        public double Operate(params double[] args)
        {
            if (args[0] < 0) throw new ArgumentException("No se puede calcular raíz de número negativo.");
            return Math.Sqrt(args[0]);
        }
    }
}
