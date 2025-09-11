using System;

namespace SimpleCalculator
{
    public class InputConverter
    {
        public static double ConvertInputToNumeric(string argTextInput)
        {
            return double.Parse(argTextInput);
            //return Convert.ToDouble(input);
        }

        public static string ValidateOperator(string argOperatorInput)
        {
            string input = argOperatorInput.ToLower().Trim();

            if (input == "+" || input == "add"
                || input == "-" || input == "substract"
                || input == "*" || input == "multiply"
                || input == "/" || input == "divide")
            {
                return argOperatorInput;
            }
            else
            {
                return "invalid";
            }
        }
    }
}