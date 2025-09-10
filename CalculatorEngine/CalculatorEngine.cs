using System;
using System.Numerics;

namespace CalculatorEngine //Changed from SimpleCalculator to Calculator Engine
{
    public static class CalculatorEngine
    {
        public static double Calculate(string argOperation, double argFirstNumber, double argSecondNumber)
        {
            //You can use switch case also here for multiple operations or use if-else-if ladder
            double result = 0;

            switch (argOperation)
            {
                case "+" when argOperation == "+":
                    result = argFirstNumber + argSecondNumber;
                    break;

                case "-" when argOperation == "-":
                    result = argFirstNumber - argSecondNumber;
                    break;

                case "/" when argOperation == "/":
                    result = argFirstNumber / argSecondNumber;
                    break;

                case "*" when argOperation == "*":
                    result = argFirstNumber * argSecondNumber;
                    break;

                case "*2" when argOperation == "*2":
                    result = argFirstNumber * argSecondNumber;
                    break;
            }

            return result;

            //if (argOperation == "+" || argOperation.ToLower() == "add")
            //{
            //    result = argFirstNumber + argSecondNumber;
            //}

            //return result;
        }
    }
}