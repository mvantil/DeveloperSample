using System;
using System.Linq;

namespace DeveloperSample.Algorithms
{
    public static class Algorithms
    {
        public static int GetFactorial(int val)
        {
            if (val < 0)
                throw new ArgumentException("Invalid Value");

            if (val == 0 || val == 1)
                return 1;

            return val * GetFactorial(val - 1);
        }

        public static string FormatSeparators(params string[] items)
        {
            if (items == null || items.Length == 0)
                return string.Empty;

            if (items.Length == 1)
                return items[0];

            var first = string.Join(", ", items.Take(items.Length - 1));
            return first + " and " + items[items.Length - 1];
        }
    }
}