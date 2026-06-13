using System;
using Xunit;
using TDDKatas;

namespace TDDKatas.Tests
{
    public class FizzBuzzTests
    {
        private readonly FizzBuzz _fizzBuzz;

        public FizzBuzzTests()
        {
            _fizzBuzz = new FizzBuzz();
        }

        [Theory]
        [InlineData(1, "1")]
        [InlineData(2, "2")]
        [InlineData(4, "4")]
        [InlineData(7, "7")]
        public void GetResult_NonDivisibleBy3Or5_ReturnsNumber(int number, string expected)
        {
            Assert.Equal(expected, _fizzBuzz.GetResult(number));
        }

        [Theory]
        [InlineData(3)]
        [InlineData(6)]
        [InlineData(9)]
        [InlineData(99)]
        public void GetResult_DivisibleBy3_ReturnsFizz(int number)
        {
            Assert.Equal("Fizz", _fizzBuzz.GetResult(number));
        }

        [Theory]
        [InlineData(5)]
        [InlineData(10)]
        [InlineData(20)]
        [InlineData(50)]
        public void GetResult_DivisibleBy5_ReturnsBuzz(int number)
        {
            Assert.Equal("Buzz", _fizzBuzz.GetResult(number));
        }

        [Theory]
        [InlineData(15)]
        [InlineData(30)]
        [InlineData(45)]
        [InlineData(60)]
        [InlineData(90)]
        public void GetResult_DivisibleBy3And5_ReturnsFizzBuzz(int number)
        {
            Assert.Equal("FizzBuzz", _fizzBuzz.GetResult(number));
        }

        [Fact]
        public void GetResult_NumberBelowRange_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _fizzBuzz.GetResult(0));
        }

        [Fact]
        public void GetResult_NumberAboveRange_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _fizzBuzz.GetResult(101));
        }

        [Fact]
        public void GetResult_NegativeNumber_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _fizzBuzz.GetResult(-1));
        }

        [Fact]
        public void PrintNumbers_DefaultRange_Returns100Items()
        {
            var results = _fizzBuzz.PrintNumbers();
            Assert.Equal(100, results.Count);
        }

        [Fact]
        public void PrintNumbers_FirstItemIsOne()
        {
            var results = _fizzBuzz.PrintNumbers();
            Assert.Equal("1", results[0]);
        }

        [Fact]
        public void PrintNumbers_ThirdItemIsFizz()
        {
            var results = _fizzBuzz.PrintNumbers();
            Assert.Equal("Fizz", results[2]);
        }

        [Fact]
        public void PrintNumbers_FifthItemIsBuzz()
        {
            var results = _fizzBuzz.PrintNumbers();
            Assert.Equal("Buzz", results[4]);
        }

        [Fact]
        public void PrintNumbers_FifteenthItemIsFizzBuzz()
        {
            var results = _fizzBuzz.PrintNumbers();
            Assert.Equal("FizzBuzz", results[14]);
        }

        [Fact]
        public void PrintNumbers_CustomRange_ReturnsCorrectCount()
        {
            var results = _fizzBuzz.PrintNumbers(1, 15);
            Assert.Equal(15, results.Count);
        }
    }
}
