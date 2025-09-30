using Interfaces;

namespace OperacionMultiplicacion
{
    public class Multiplicacion : IOperation
    {
        public string Name => "Multiplicación";
        public int Arity => 2;

        public double Operate(params double[] args)
        {
            return args[0] * args[1];
        }
    }
}
