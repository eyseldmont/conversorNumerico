using Interfaces;
using System;

namespace OperacionDivision
{
    public class Division : IOperation
    {
        public string Name => "División";
        public int Arity => 2;

        public double Operate(params double[] args)
        {
            if (args[1] == 0) throw new DivideByZeroException("No se puede dividir entre cero.");
            return args[0] / args[1];
        }
    }
}
