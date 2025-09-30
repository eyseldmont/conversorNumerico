namespace Interfaces
{
    // Conversores (Binario, Decimal, Hex, etc.)
    public interface IBaseConverter
    {
        string Name { get; }

        // Convierte el input (string) a decimal
        double ToDecimal(string input);

        // Convierte desde decimal a la representación de este sistema
        string FromDecimal(double value);
    }

    // Operaciones (Suma, Resta, NOT, AND, etc.)
    public interface IOperation
    {
        string Name { get; }

        // 1 = unaria (NOT, complemento), 2 = binaria (suma, resta, etc.)
        int Arity { get; }

        // Para operaciones unarias
        double Operate(double a);

        // Para operaciones binarias
        double Operate(double a, double b);
    }
}
