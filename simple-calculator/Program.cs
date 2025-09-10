using System;


namespace SimpleCalculator
{
    using CalculatorEngine;
    using System.Text;

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Class to convert user input
                // InputConverter inputConverter = new InputConverter();
                // As InputConverter has become a static, this is no longer needed, and it can be called
                // directly without calling a new one
                // Class to perform actual calculations
                Console.WriteLine("Welcome to Simple Calculator\nEnter your first number then press Enter:");
                double firstNumber = InputConverter.ConvertInputToNumeric(Console.ReadLine());
                Console.WriteLine("Enter your operation sign:\nAddition [ + ]; Substraction [ - ]; " +
                    "Multiplication [ * ]; Division [ / ]; Square [ *2 ]\nthen press Enter:");
                string operation = Console.ReadLine();//Calls InputConverter
                
                StringBuilder returnedString = new StringBuilder($"The result of {firstNumber}");
                
                double secondNumber;
                double result;
                if (operation == "*2")
                {
                    secondNumber = firstNumber;
                    result = CalculatorEngine.Calculate(operation, firstNumber, secondNumber);
                    returnedString.Append($" square is {result}");
                }
                else
                {
                    Console.WriteLine("Enter your second number then press Enter:");
                    secondNumber = InputConverter.ConvertInputToNumeric(Console.ReadLine()); //Call InputConverter
                    result = CalculatorEngine.Calculate(operation, firstNumber, secondNumber);
                    returnedString.Append($"{operation} {secondNumber} is {result}");
                }

                Console.WriteLine(returnedString);

            }
            catch (Exception ex)
            {
                // Normally, we'd log this error to a file.
                Console.WriteLine(ex.Message);
            }

        }
    }
}