using Xunit;
using RPNEvaluator;

namespace RPNEvaluator.Tests
{
    public class RPNEValuatorTests
    {
        // [Fact] = a single, fixed test
        [Fact]
        public void TestOnePlusOne()
        {
            var result = RPNEvaluator.Evaluate("1 1 +", null);
            Assert.Equal(result, 2);
        }

        // [Theory] = multiple tests with parameters
        [Theory]
        [InlineData("0 1 *", 0)]
        [InlineData("1 1 -", 0)]
        public void TestFormula(string formula, int expected)
        {
            var result = RPNEvaluator.evaluate(formula, null);
            Assert.Equal(result, expected);
        }
    }
}