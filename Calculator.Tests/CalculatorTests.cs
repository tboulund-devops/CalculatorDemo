using Xunit;

namespace CalculatorDemo.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_ReturnsSum()
    {
        // Arrange
        var calculator = new Calculator();
        int a = 2, b = 3;

        // Act
        var result = calculator.Add(a, b);

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Subtract_ReturnsDifference()
    {
        // Arrange
        var calculator = new Calculator();
        int a = 7, b = 3;

        // Act
        var result = calculator.Subtract(a, b);

        // Assert
        Assert.Equal(4, result);
    }

    [Fact]
    public void Multiply_ReturnsProduct()
    {
        // Arrange
        var calculator = new Calculator();
        int a = 4, b = 1; // MUTANT ALERT

        // Act
        var result = calculator.Multiply(a, b);

        // Assert
        Assert.Equal(4, result);
    }

    [Fact]
    public void Divide_ReturnsQuotient()
    {
        // Arrange
        var calculator = new Calculator();
        int a = 8, b = 2;

        // Act
        var result = calculator.Divide(a, b);

        // Assert
        Assert.Equal(4, result);
    }

    [Fact]
    public void IsPositive_PositiveNumber_ReturnsTrue()
    {
        // Arrange
        var calculator = new Calculator();
        int number = 5;

        // Act
        var result = calculator.IsPositive(number);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsPositive_NegativeNumber_ReturnsFalse()
    {
        // Arrange
        var calculator = new Calculator();
        int number = -5;

        // Act
        var result = calculator.IsPositive(number);

        // Assert
        Assert.False(result);
    }
}
