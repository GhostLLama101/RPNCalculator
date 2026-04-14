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
        // integers
        [InlineData("0 1 *", 0)]
        [InlineData("1 1 +", 2)]
        [InlineData("1 1 -", 0)]
        [InlineData("1 2 -", -1)]
        [InlineData("1 2 /", 0)]
        [InlineData("1 2 %", 1)]

        public void TestFormula(string formula, int expected)
        {
            var result = RPNEvaluator.Evaluate(formula, null);
            Assert.Equal(result, expected);
        }

        [Theory]
        // floats
        [InlineData("5 5 *", 25)]
        [InlineData("1.5 a +", 6.5)]
        [InlineData("5.5 4.5 -", 1.0)]
        [InlineData("4.5 5.5 -", -1.0)]
        [InlineData("1.0 2.0 /", 0.5)]
        [InlineData("0.0 1.0 /", 0.0)] // should be zero a / b 
        [InlineData("7.0 3.0 %", 1.0)]
        [InlineData("a b +", 12.0)]
        [InlineData("a b -", -2.0)]
        [InlineData("b b -", 0.0)]
        [InlineData("b b + b -", 7.0)]

        public void TestDictionary(string formula, float expected)
        {

            Dictionary<string, float> dict = new Dictionary<string, float>()
            {
                { "a", 5.0f },
                { "b", 7.0f }
            }
            ;
            var result = RPNEvaluator.Evaluatef(formula, dict);
            Assert.Equal(result, expected);
        }

        [Fact]
        public void TestDividedByZeroERROR()
        {
            Dictionary<string, float> dictf = new Dictionary<string, float>();
            Dictionary<string, int> dict = new Dictionary<string, int>();
            Assert.Throws<DivideByZeroException>(() => RPNEvaluator.Evaluate("10 0 /", null));
            Assert.Throws<DivideByZeroException>(() => RPNEvaluator.Evaluatef("1.0 0.0 /", dict));
            Assert.Throws<DivideByZeroException>(() => RPNEvaluator.Evaluatef("1.0 0.0 /", dictf));
        }

        [Fact]
        public void TestNotAnOpperator()
            {
            Assert.Throws<FormatException>(() => RPNEvaluator.Evaluate("1 1 ! 2 !", null));
            }
    }
}