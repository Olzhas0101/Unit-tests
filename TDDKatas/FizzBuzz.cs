using System;
using System.Collections.Generic;

namespace TDDKatas
{
    public class FizzBuzz
    {
        public string GetResult(int number)
        {
            if (number < 1 || number > 100)
                throw new ArgumentOutOfRangeException(
                    nameof(number), "Number must be between 1 and 100.");

            if (number % 15 == 0)
                return "FizzBuzz";
            if (number % 3 == 0)
                return "Fizz";
            if (number % 5 == 0)
                return "Buzz";

            return number.ToString();
        }

        public List<string> PrintNumbers(int from = 1, int to = 100)
        {
            var results = new List<string>();

            for (int i = from; i <= to; i++)
            {
                results.Add(GetResult(i));
            }

            return results;
        }
    }
}
