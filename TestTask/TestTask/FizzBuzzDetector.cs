using System;
using System.Collections.Generic;
using System.Text;

namespace TestTask
{
    /// <summary>
    /// Replaces every third alphanumeric word with "Fizz", every fifth with "Buzz",
    /// and every fifteenth with "FizzBuzz", while counting total replacements.
    /// </summary>
   
    public class FizzBuzzDetector
    {
        private const int MinInputLength = 7;
        private const int MaxInputLength = 100;

        /// <summary>
        /// Processes the input string and replaces every 3rd, 5th, and 15th alphanumeric word.
        /// </summary>
        /// <param name="input">The input text with length between 7 and 100 characters.</param>
        /// <returns>A <see cref="FizzBuzzResult"/> containing the transformed text and replacement count.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="input"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the length of <paramref name="input"/> is less than 7 or greater than 100.
        /// </exception>
        public FizzBuzzResult GetOverlappings(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input), "Input cannot be null.");
            }
            if (input.Length < MinInputLength || input.Length > MaxInputLength)
            {
                throw new ArgumentOutOfRangeException(nameof(input), $"Input length must be between {MinInputLength} and {MaxInputLength} characters.");
            }

            var output = new StringBuilder(input.Length);
            int wordIndex = 0;
            int count = 0;
            int i = 0;
            while (i < input.Length)
            {
                if (IsAlphanumeric(input[i]))
                {
                    int wordStart = i;
                    while (i < input.Length && IsWordCharacter(input, i))
                    {
                        i++;
                    }
                    wordIndex++;
                    bool isThird = wordIndex % 3 == 0;
                    bool isFifth = wordIndex % 5 == 0;
                    if (isThird && isFifth)
                    {
                        output.Append("FizzBuzz");
                        count++;
                    }
                    else if (isThird)
                    {
                        output.Append("Fizz");
                        count++;
                    }
                    else if (isFifth)
                    {
                        output.Append("Buzz");
                        count++;
                    }
                    else
                    {
                        output.Append(input, wordStart, i - wordStart);
                    }
                }
                else
                {
                    output.Append(input[i]);
                    i++;
                }
            }
            return new FizzBuzzResult(output.ToString(), count);
        }
        private static bool IsWordCharacter(string text, int index)
        {
            char current = text[index];
            if (IsAlphanumeric(current))
            {
                return true;
            }
            if ((current == '\'' || current == '\u2019') &&
                index > 0 &&
                index + 1 < text.Length &&
                IsAlphanumeric(text[index - 1]) &&
                IsAlphanumeric(text[index + 1]))
            {
                return true;
            }
            return false;

        }
        private static bool IsAlphanumeric(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9');
        }
    }
}
