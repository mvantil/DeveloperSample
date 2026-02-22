using System;
using Xunit;

namespace DeveloperSample.Algorithms
{
    public class AlgorithmTest
    {
        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 1)]
        [InlineData(5, 120)]
        public void GetFactorial_WithValidNumber_ReturnsCorrectFactorial(int num, int expected)
        {
            Assert.Equal(expected, Algorithms.GetFactorial(num));
        }

        [Fact]
        public void GetFactorial_WithNegativeNumber_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => Algorithms.GetFactorial(-1));
        }

        [Theory]
        [InlineData(new string[] { }, "")]
        [InlineData(new[] { "a" }, "a")]
        [InlineData(new[] { "a", "b" }, "a and b")]
        [InlineData(new[] { "one", "two", "three", "four" }, "one, two, three and four")]
        public void FormatSeparators_WithItems_ReturnsFormattedString(string[] items, string expected)
        {
            Assert.Equal(expected, Algorithms.FormatSeparators(items));
        }

        [Fact]
        public void FormatSeparators_WithNullInput_ReturnsEmpty()
        {
            var result = Algorithms.FormatSeparators(null);
            Assert.Equal(string.Empty, result);
        }
    }
}