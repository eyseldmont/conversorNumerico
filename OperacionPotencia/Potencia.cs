using Interfaces;
using System;

namespace OperacionPotencia
{
    public class Potencia : IOperation
    {
        public string Name => "Potencia";
        public int Arity => 2;

        public double Operate(params double[] args)
        {
            return Math.Pow(args[0], args[1]);
        }
    }
}
