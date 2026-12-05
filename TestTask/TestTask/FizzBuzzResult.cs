using System;
using System.Collections.Generic;
using System.Text;

namespace TestTask
{
    /// <summary>
    /// Represents the output of <see cref="FizzBuzzDetector.GetOverlappings"/>.
    /// </summary>
    public class FizzBuzzResult
    {
        /// <summary>
        /// Gets the processed string with every third and fifth word replaced.
        /// </summary>
        
        public string OutputString { get; }

        /// <summary>
        /// Gets the total number of Fizz, Buzz, and FizzBuzz replacements made.
        /// </summary>
        
        public int Count { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="FizzBuzzResult"/> class.
        /// </summary>
        /// <param name="outputString">The resulting string after replacements.</param>
        /// <param name="count">The total count of replacements.</param>
        public FizzBuzzResult(string outputString, int count)
        {
            OutputString = outputString;
            Count = count;
        }
    }
}
 