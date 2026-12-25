using GithubActionTutorial;
using Xunit;

namespace GithubActionTutorial.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_ReturnsSumOfTwoNumbers()
    {
        var calculator = new Calculator();

        Assert.Equal(5, calculator.Add(2, 3));
    }
}
