using System;
using NUnit.Framework;
using TestTask;

namespace TestTask.Tests
{
    /// <summary>
    /// Unit tests for <see cref="FizzBuzzDetector"/>.
    /// </summary>
    [TestFixture]
    public class FizzBuzzDetectorTests
    {
        private FizzBuzzDetector _detector = null!;

        [SetUp]
        public void SetUp()
        {
            _detector = new FizzBuzzDetector();
        }

        [Test]
        public void GetOverlappingsReturnsExpectedTextAndCountForSampleInput()
        {
            string input =
                "Mary had a little lamb\n" +
                "Little lamb, little lamb\n" +
                "Mary had a little lamb\n" +
                "It's fleece was white as snow";

            string expectedOutput =
                "Mary had Fizz little Buzz\n" +
                "Fizz lamb, little Fizz\n" +
                "Buzz had Fizz little lamb\n" +
                "FizzBuzz fleece was Fizz as Buzz";

            FizzBuzzResult result = _detector.GetOverlappings(input);

            Assert.That(result.OutputString, Is.EqualTo(expectedOutput));
            Assert.That(result.Count, Is.EqualTo(9));
        }

        [Test]
        public void GetOverlappingsThrowsArgumentNullExceptionWhenInputIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null!));
        }

        [TestCase("")]
        [TestCase("short")]
        [TestCase("123456")]
        public void GetOverlappingsThrowsWhenInputIsShorterThanSevenCharacters(string input)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _detector.GetOverlappings(input));
        }

        [Test]
        public void GetOverlappingsThrowsWhenInputIsLongerThanHundredCharacters()
        {
            string input = new string('a', 101);

            Assert.Throws<ArgumentOutOfRangeException>(() => _detector.GetOverlappings(input));
        }

        [Test]
        public void GetOverlappingsProcessesMinimumBoundaryLengthSeven()
        {
            string input = "a b c d";

            FizzBuzzResult result = _detector.GetOverlappings(input);

            Assert.That(result.OutputString, Is.EqualTo("a b Fizz d"));
            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void GetOverlappingsProcessesMaximumBoundaryLengthHundred()
        {
            string input = new string('x', 100);

            FizzBuzzResult result = _detector.GetOverlappings(input);

            Assert.That(result.OutputString, Is.EqualTo(input));
            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public void GetOverlappingsSkipsStandaloneSymbolsAndPreservesPunctuation()
        {
            string input = "One, two! --- three? @#$ four... five.";

            FizzBuzzResult result = _detector.GetOverlappings(input);

            Assert.That(result.OutputString, Is.EqualTo("One, two! --- Fizz? @#$ four... Buzz."));
            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public void GetOverlappingsReplacesAlphanumericWordsContainingDigits()
        {
            string input = "item1 item2 300 item4 500 6th";

            FizzBuzzResult result = _detector.GetOverlappings(input);

            Assert.That(result.OutputString, Is.EqualTo("item1 item2 Fizz item4 Buzz Fizz"));
            Assert.That(result.Count, Is.EqualTo(3));
        }

        [Test]
        public void GetOverlappingsReturnsUnchangedStringAndZeroCountForSymbolsOnly()
        {
            string input = "--- !!! ??? @#$%";

            FizzBuzzResult result = _detector.GetOverlappings(input);

            Assert.That(result.OutputString, Is.EqualTo(input));
            Assert.That(result.Count, Is.EqualTo(0));
        }
    }
}