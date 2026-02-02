using StudentMathSystem.Application;

namespace StudentMathSystem.Tests;

public class UnitTest1
{
    [Fact]
    public void Evaluator_Computes_Expression_With_Precedence()
    {
        var evaluator = new MathExpressionEvaluator();
        var result = evaluator.Evaluate("6*2+3-4");
        Assert.Equal(11, result);
    }
}
