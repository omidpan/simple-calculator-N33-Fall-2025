using System;

//namespace SimpleCalculator //Unnecessary as it has become a static class
//{
    public static class InputConverter
    {
        public static double ConvertInputToNumeric(string argTextInput)
        {
            return double.Parse(argTextInput);
            //return Convert.ToDouble(input);
        }
    }
//}