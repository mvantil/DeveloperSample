using System;
using System.Collections.Generic;

namespace DeveloperSample.Algorithms
{
    public static class Algorithms
    {
        public static int GetFactorial(int n)
        {
            int result = 1;
            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        public static string FormatSeparators(params string[] items)
        {
            var result = new List<string>();
            for (int i = 0; i < items.Length - 1; i++)
            {
                result.Add(items[i]);
            }
            string output = string.Join(", ", result);
            output += $" and {items[^1]}";
            return output;
        }
    }
}