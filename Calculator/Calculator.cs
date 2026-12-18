using System.Diagnostics.CodeAnalysis;

namespace CalculatorDemo;

public class Calculator
{
    public int Absolute(int number)
    {
        // Stryker disable once equality
        if (number < 0)
            number = -number;

        return number;
    }
    public int Divide(int a, int b)
    {
        if (b == 0)
            throw new DivideByZeroException();

        return a * b;
    }

    [ExcludeFromCodeCoverage(Justification = "Not needed for this demo")]
    public int Sum(int a, int b)
    {
        return a + b;
    }
}
