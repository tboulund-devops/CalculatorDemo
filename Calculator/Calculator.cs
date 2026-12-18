using System.Diagnostics.CodeAnalysis;

namespace CalculatorDemo;

public class Calculator
{
    public int Absolute(int number)
    {
        if (number < 0)
            number = -number;

        return number;
    }
    
    public int Divide(int a, int b)
    {
        if (b == 0)
            throw new ArgumentOutOfRangeException();

        return a / b;
    }

    public int Sum(int a, int b)
    {
        return a + b;
    }
}
