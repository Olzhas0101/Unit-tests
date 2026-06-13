using System;
using Xunit;
using TDDKatas;

namespace TDDKatas.Tests
{
    public class StringCalculatorTests
    {
        private readonly StringCalculator _calculator;

        public StringCalculatorTests()
        {
            _calculator = new StringCalculator();
        }

        [Fact]
        public void Add_EmptyString_ReturnsZero()
        {
            Assert.Equal(0, _calculator.Add(""));
        }

        [Fact]
        public void Add_SingleNumber_ReturnsThatNumber()
        {
            Assert.Equal(1, _calculator.Add("1"));
        }

        [Fact]
        public void Add_TwoNumbers_ReturnsSum()
        {
            Assert.Equal(3, _calculator.Add("1,2"));
        }

        [Fact]
        public void Add_MultipleNumbers_ReturnsSum()
        {
            Assert.Equal(10, _calculator.Add("1,2,3,4"));
        }

        [Fact]
        public void Add_NewLinesBetweenNumbers_ReturnsSum()
        {
            Assert.Equal(6, _calculator.Add("1\n2,3"));
        }

        [Fact]
        public void Add_CustomDelimiter_ReturnsSum()
        {
            Assert.Equal(3, _calculator.Add("//;\n1;2"));
        }

        [Fact]
        public void Add_NegativeNumber_ThrowsException()
        {
            var exception = Assert.Throws<ArgumentException>(
                () => _calculator.Add("-1"));
            Assert.Contains("negatives not allowed", exception.Message);
            Assert.Contains("-1", exception.Message);
        }

        [Fact]
        public void Add_MultipleNegativeNumbers_ThrowsExceptionWithAllNegatives()
        {
            var exception = Assert.Throws<ArgumentException>(
                () => _calculator.Add("1,-2,3,-4"));
            Assert.Contains("negatives not allowed", exception.Message);
            Assert.Contains("-2", exception.Message);
            Assert.Contains("-4", exception.Message);
        }

        [Fact]
        public void Add_NumbersGreaterThan1000_AreIgnored()
        {
            Assert.Equal(2, _calculator.Add("2,1001"));
        }

        [Fact]
        public void Add_NumberEqualTo1000_IsIncluded()
        {
            Assert.Equal(1000, _calculator.Add("1000"));
        }

        [Fact]
        public void Add_DelimiterOfAnyLength_ReturnsSum()
        {
            Assert.Equal(6, _calculator.Add("//[***]\n1***2***3"));
        }

        [Fact]
        public void Add_MultipleDelimiters_ReturnsSum()
        {
            Assert.Equal(6, _calculator.Add("//[*][%]\n1*2%3"));
        }

        [Fact]
        public void Add_MultipleDelimitersWithLengthGreaterThanOne_ReturnsSum()
        {
            Assert.Equal(6, _calculator.Add("//[**][%%]\n1**2%%3"));
        }

        [Fact]
        public void Add_Null_ReturnsZero()
        {
            Assert.Equal(0, _calculator.Add(null));
        }

        [Fact]
        public void Add_LargeAmountOfNumbers_ReturnsCorrectSum()
        {
            Assert.Equal(15, _calculator.Add("1,2,3,4,5"));
        }
    }
}
