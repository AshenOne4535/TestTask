using System;
using System.Collections.Generic;
using System.Text;

namespace TestTask
{
    public class FizzBuzzResult
    {
        public string OutputString { get; }

        public int Count { get; }

        public FizzBuzzResult(string outputString, int count)
        {
            OutputString = outputString;
            Count = count;
        }
    }
}
