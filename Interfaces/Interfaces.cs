namespace Interfaces
{
    // Conversores (Binario, Decimal, Hex, etc.)
    public interface IBaseConverter
    {
        string Name { get; }
        double ToDecimal(string input);
        string FromDecimal(double value);
    }

    // Operaciones (Suma, Resta, NOT, AND, etc.)
    public interface IOperation
    {
        string Name { get; }
        int Arity { get; } // 1 = unaria (NOT, complemento), 2 = binaria (suma, resta, etc.)

        // Para operaciones unarias
        double Operate(double a);

        // Para operaciones binarias
        double Operate(double a, double b);
    }
}
