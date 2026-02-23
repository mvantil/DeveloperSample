using System;
using System.Linq;

namespace DeveloperSample.Algorithms
{
    // Ideal to use long or BigInt as return type than int as value might overflow easily.
    public static class Algorithms
    {
        private const string SEPARATOR = ", ";

        /// <summary>
        /// Calculates the factorial for a given input.
        /// </summary>
        /// <param name="number"></param>
        /// <returns>
        /// Ideal to use long or BigInteger as return type than int as value might overflow easily.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static long GetFactorial(int n) => GetFactorialIteratively(n);

        //TODO: Needs to confirm the behavior when items param is null or empty. returning empty string for now.
        /// <summary>
        /// Formats string. 
        /// </summary>
        /// <param name="items"></param>
        /// <returns>formtted string</returns>
        public static string FormatSeparators(params string[] items) => Format(items, SEPARATOR);

        #region Private methods

        /// <summary>
        /// Factorial can be achieved by recursive method, but not efficient as it takes O(n) space and can cause the stackoverflow exception
        /// Big O:
        ///     Recursive approach -> Time complexity: O(n), Space complexity: O(n) 
        ///     Iterative approach -> Time complexity: O(n), Space complexity: O(1) 
        /// </summary>
        /// <param name="number"></param>
        /// <returns> Fcatorial value</returns>
        /// <exception cref="ArgumentOutOfRangeException">Must be a non-negative input</exception>
        private static long GetFactorialIteratively(int number)
        {
            if (number < 0)
                throw new ArgumentOutOfRangeException(nameof(number), "Must be a non-negative number");

            if (number is 0 or 1)
                return 1;

            long factorial = 1;

            for (int i = 2; i <= number; i++)
            {
                factorial *= i;
            }


            return factorial;
        }

        /// <summary>
        ///  Formats input string based on provided separator.
        /// Big O:
        ///     Time complexity: O(n*k), Space complexity: O(n*k) where n: number of items & k: average string length
        /// </summary>
        /// <param name="items"></param>
        /// <returns>Formatted string</returns>
        private static string Format(string[] items, string separator)
        {
            if (items is null || items.Length == 0) return string.Empty;

            // For empty strings and white spaces, needs to be clarified with reviewer but assuming to filter them for now
            var filteredArray = items.Where(item => !string.IsNullOrWhiteSpace(item)).ToArray();

            if (filteredArray.Length == 0) return string.Empty;
            if (filteredArray.Length == 1) return filteredArray[0];

            if (filteredArray.Length == 2) return $"{filteredArray[0]} and {filteredArray[1]}";

            return string.Join(separator, filteredArray[..^1]) + $" and {filteredArray[^1]}";
        }

        #endregion
    }
}