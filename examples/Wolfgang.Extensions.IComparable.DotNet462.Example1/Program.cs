using System;

namespace Wolfgang.Extensions.IComparable.DotNet462.Example1
{
    internal static class Program
    {
        private static void Main()
        {
            Console.ForegroundColor = ConsoleColor.White;

            int[] values = { 1, 2, 9, 10 };

            foreach (var value in values)
            {
                Console.WriteLine($"   {value,2} IsBetween 1 and 10: {value.IsBetween(1, 10)}");
            }

            Console.WriteLine();

            foreach (var value in values)
            {
                Console.WriteLine($"   {value,2} IsInRange 1 and 10: {value.IsInRange(1, 10)}");
            }

            Console.WriteLine();

            foreach (var value in values)
            {
                Console.WriteLine($"   {value,2} IsGreaterThan 9: {value.IsGreaterThan(9)}, IsGreaterThanOrEqualTo 9: {value.IsGreaterThanOrEqualTo(9)}");
            }

            Console.WriteLine();

            foreach (var value in values)
            {
                Console.WriteLine($"   {value,2} IsLessThan 2: {value.IsLessThan(2)}, IsLessThanOrEqualTo 2: {value.IsLessThanOrEqualTo(2)}");
            }

            Console.WriteLine();

            foreach (var value in values)
            {
                Console.WriteLine($"   {value,2} Clamp to 2 and 9: {value.Clamp(2, 9)}");
            }

            Console.WriteLine();

            Console.WriteLine($"   Min of 5 and the values: {5.Min(values)}");
            Console.WriteLine($"   Max of 5, 3 and 8: {5.Max(3, 8)}");
            Console.WriteLine($"   Value nearest to 7: {7.NearestTo(values, (a, b) => Math.Abs(a - b))}");

            Console.WriteLine();

            Console.ResetColor();
        }
    }
}
