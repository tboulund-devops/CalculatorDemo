# Calculator demo

Prerequisites: .NET 8 SDK and NuGet access. Run from the solution directory.

## 1. Baseline

```sh
dotnet restore
dotnet test
dotnet test --collect:"XPlat Code Coverage"
```

Find coverage.cobertura.xml under Calculator.Tests/TestResults. Inspect line and branch rates. Six tests are expected to pass. The divide-by-zero path is intentionally uncovered.

## 2. Mutation testing

```sh
dotnet tool restore
cd Calculator.Tests
dotnet stryker
```

Open the HTML report under StrykerOutput. Look for surviving mutants and mutants with no coverage. Exact mutants and scores depend on the tool version.

## 3. Improve coverage

Add this test inside CalculatorTests:

```csharp
[Fact]
public void Divide_ByZero_Throws()
{
    // Arrange
    var calculator = new Calculator();
    int a = 8, b = 0;

    // Act
    Action act = () => calculator.Divide(a, b);

    // Assert
    Assert.Throws<DivideByZeroException>(act);
}
```

Repeat coverage and mutation testing. Full line and branch coverage is expected, but coverage alone cannot guarantee strong tests.

## 4. Kill surviving mutants

Change Multiply's inputs to 3 and 4 and its expected result to 12. The original 2 * 2 and 2 + 2 both yield 4.

Add a boundary test:

```csharp
[Fact]
public void IsPositive_Zero_ReturnsFalse()
{
    // Arrange
    var calculator = new Calculator();
    int number = 0;

    // Act
    var result = calculator.IsPositive(number);

    // Assert
    Assert.False(result);
}
```

This distinguishes > from >=. Rerun both tools and compare the results. Review any remaining mutants before setting a CI mutation-score gate (for example, change the break threshold from 0 to 80). The initial threshold is deliberately non-blocking.

Division uses integer arithmetic. This is a teaching project, not a production calculator. Tool execution has not been verified in the authoring environment because the .NET SDK is unavailable there.
