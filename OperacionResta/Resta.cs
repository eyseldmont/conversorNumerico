using Interfaces;

namespace OperacionResta
{
    public class Resta : IOperation
    {
        public string Name => "Resta";
        public int Arity => 2;

        public double Operate(params double[] args)
        {
            return args[0] - args[1];
        }
    }
}
