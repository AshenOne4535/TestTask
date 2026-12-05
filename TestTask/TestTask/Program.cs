using System;
using TestTask;

namespace FizzBuzzApp
{
    /// <summary>
    /// Entry point demonstrating <see cref="FizzBuzzDetector"/> on the sample input.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Runs the sample FizzBuzz word replacement scenario.
        /// </summary>
        public static void Main()
        {
            string input =
                "Mary had a little lamb\n" +
                "Little lamb, little lamb\n" +
                "Mary had a little lamb\n" +
                "It's fleece was white as snow";
            var detector = new FizzBuzzDetector();
            FizzBuzzResult result = detector.GetOverlappings(input);
            Console.WriteLine("output string:");
            Console.WriteLine(result.OutputString);
            Console.WriteLine();
            Console.WriteLine($"count: {result.Count}");
        }
    }
}