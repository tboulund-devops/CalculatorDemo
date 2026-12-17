using Xunit;

namespace CalculatorDemo.Tests;

public class CalculatorTests
{
    [Fact]
    public void Divide_ReturnsQuotient()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Divide(4, 1);

        // Assert
        Assert.Equal(4, result);
    }
    // [Fact]
    // public void Divide_ZeroDivisorThrows()
    // {
    //     // Arrange
    //     var calculator = new Calculator();
    //
    //     // Act
    //     Action act = () => calculator.Divide(10, 0);
    //
    //     // Assert
    //     Assert.Throws<DivideByZeroException>(act);
    // }
    //
    //
    // [Fact]
    // public void Absolute_ReturnsPositive()
    // {
    //     // Arrange
    //     var calculator = new Calculator();
    //
    //     // Act
    //     var result = calculator.Absolute(-5);
    //
    //     // Assert
    //     Assert.Equal(5, result);
    // }
}
