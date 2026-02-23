using System;
using System.Collections.Generic;
using Xunit;

namespace DeveloperSample.Algorithms
{
    public class AlgorithmTest
    {
        public static IEnumerable<object[]> NullOrEmptyCases => new List<Object[]>
        {
            new object[] { null },
            new object[] { new string[]{ ""} },
            new object[] { new string[]{ "  "} },
            new object[] { new string[]{ "", "  "} },
            new object[] { new string[]{ } }
        };

        [Fact]
        public void CanGetFactorial()
        {
            Assert.Equal(24, Algorithms.GetFactorial(4));
        }

        [Fact]
        public void CanFormatSeparators()
        {
            Assert.Equal("a, b and c", Algorithms.FormatSeparators("a", "b", "c"));
        }


        #region Additional tests

        // positive path
        [Theory]
        [InlineData(0,1)]
        [InlineData(1,1)]
        [InlineData(2,2)]
        public void CanGetFactorial_ReturnsExpectedValue_ForValidInput(int number, long expectedFactorialValue)
        {
            Assert.Equal(expectedFactorialValue, Algorithms.GetFactorial(number));
        }

        // negative path
        [Theory]
        [InlineData(-1)]
        [InlineData(-2)]
        public void CanGetFactorial_ReturnsExpectedValue_ForInvalidInput(int number)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Algorithms.GetFactorial(number));
        }


        // positive path
        [Theory]
        [InlineData(new[] { "a" }, "a")]
        [InlineData(new[] { "a", "b" }, "a and b")]
        [InlineData(new[] { "a", "b", ""}, "a and b")]
        [InlineData(new[] { "a", "b", "   " }, "a and b")]
        [InlineData(new[] { "a", "b", "", "   ", "c" }, "a, b and c")]
        public void CanFormatSeparators_ReturnsExpectedString_ForValidInput(string[] input, string expectedOutput)
        {
            Assert.Equal(expectedOutput, Algorithms.FormatSeparators(input));
        }

        // negative path
        [Theory]
        [MemberData(nameof(NullOrEmptyCases))]
        public void CanFormatSeparators_ReturnsEmptyString_ForInvalidInput(string[] input)
        {
            Assert.Equal(string.Empty, Algorithms.FormatSeparators(input));
        }
        #endregion
    }
}