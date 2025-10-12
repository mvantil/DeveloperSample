using System;
using System.Linq;

namespace DeveloperSample.Algorithms
{
    public static class Algorithms
    {
        //Get factorial for an input number
        public static int GetFactorial(int n)
        {
            if (n > 0)
            {
                int factorial = 1;
                for (int i = 1; i <= n; i++)
                {
                    factorial = factorial * i;
                }
                return factorial;
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        public static string FormatSeparators(params string[] items)
        {
            string separatorValue = string.Empty;
            if (items == null || items.Length == 0)
            {
                throw new NotImplementedException();
            }
            if (items.Length == 1)
            {
                separatorValue = items[0];
            }
            if (items.Length == 2)
            {
                separatorValue = $"{items[0]} and {items[1]}";
            }
            var allValues = string.Join(", ", items[..^1]);
            separatorValue = $"{allValues} and {items[^1]}";
            return separatorValue;
        }
    }
}