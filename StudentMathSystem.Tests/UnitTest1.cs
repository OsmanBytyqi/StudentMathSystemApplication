using StudentMathSystem.Application;
using Xunit;

namespace StudentMathSystem.Tests
{
    public class UnitTest1
    {
        [Theory]
        [InlineData("6*2+3-4", 11)]   // 6*2=12, 12+3=15, 15-4=11
        [InlineData("6/3+3-2", 3)]    // 6/3=2, 2+3=5, 5-2=3
        [InlineData("2+3*4", 14)]     // 3*4=12, 12+2=14
        [InlineData("10-2*3", 4)]     // 2*3=6, 10-6=4
        [InlineData("8/2+5", 9)]      // 8/2=4, 4+5=9
        [InlineData("7+3*2-1", 12)]   // 3*2=6, 7+6=13, 13-1=12
        [InlineData("20/5/2", 2)]     // 20/5=4, 4/2=2
        public void Evaluator_Computes_Expressions_Correctly(string expression, int expected)
        {
            var evaluator = new MathExpressionEvaluator();
            var result = evaluator.Evaluate(expression);
            Assert.Equal(expected, result);
        }
    }
}
