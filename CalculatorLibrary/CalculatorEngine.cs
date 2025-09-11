using System;

namespace CalculatorLibrary
{
    public static class CalculatorEngine
    {
        public static double Calculate(string argOperation, double argFirstNumber, double argSecondNumber)
        {
            double result = 0;

            if (argOperation == "+" || argOperation.ToLower() == "add")
            {
                result = argFirstNumber + argSecondNumber;
            }
            else if (argOperation == "-" || argOperation.ToLower() == "substract")
            {
                result = argFirstNumber - argSecondNumber;
            }
            else if (argOperation == "*" || argOperation.ToLower() == "multiply")
            {
                result = argFirstNumber * argSecondNumber;
            }
            else if (argOperation == "/" || argOperation.ToLower() == "divide")
            {
                result = argFirstNumber / argSecondNumber;
            }
            else if (argOperation == "%" || argOperation.ToLower() == "modulus")
            {
                result = argFirstNumber % argSecondNumber;
            }
            else
            {
                // Handle unsupported operations or invalid input
                throw new InvalidOperationException("Unsupported operation.");
            }

            return result;
        }
    }
}