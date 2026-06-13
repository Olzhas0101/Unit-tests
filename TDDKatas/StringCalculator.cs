using System;
using System.Collections.Generic;
using System.Linq;

namespace TDDKatas
{
    public class StringCalculator
    {
        public int Add(string numbers)
        {
            if (numbers == "" || numbers == null)
                return 0;

            List<string> delimiters = new List<string>();
            delimiters.Add(",");
            delimiters.Add("\n");

            string numbersToProcess = numbers;

            if (numbers.StartsWith("//"))
            {
                int newLineIndex = numbers.IndexOf('\n');
                string delimiterSection = numbers.Substring(2, newLineIndex - 2);
                numbersToProcess = numbers.Substring(newLineIndex + 1);

                if (delimiterSection.StartsWith("[") && delimiterSection.EndsWith("]"))
                {
                    delimiters = new List<string>();
                    string inner = delimiterSection.Substring(1, delimiterSection.Length - 2);
                    string[] parts = inner.Split("][");
                    for (int i = 0; i < parts.Length; i++)
                    {
                        delimiters.Add(parts[i]);
                    }
                }
                else
                {
                    delimiters.Add(delimiterSection);
                }
            }

            string[] splitNumbers = numbersToProcess.Split(delimiters.ToArray(), StringSplitOptions.None);

            List<int> parsedNumbers = new List<int>();
            foreach (string s in splitNumbers)
            {
                int parsed = int.Parse(s);
                parsedNumbers.Add(parsed);
            }

            List<int> negativeNumbers = new List<int>();
            foreach (int n in parsedNumbers)
            {
                if (n < 0)
                    negativeNumbers.Add(n);
            }

            if (negativeNumbers.Count > 0)
            {
                string negStr = string.Join(", ", negativeNumbers);
                throw new ArgumentException("negatives not allowed: " + negStr);
            }

            int result = 0;
            for (int i = 0; i < parsedNumbers.Count; i++)
            {
                if (parsedNumbers[i] <= 1000)
                {
                    result += parsedNumbers[i];
                }
            }

            return result;
        }
    }
}
