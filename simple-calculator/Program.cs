using System;
using CalculatorLibrary;
using System.Text;
namespace SimpleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Class to convert user input
                

                // Class to perform actual calculations
                
                Console.WriteLine("Welcome to Simple Calculator\nEnter  your first number then press Enter:");
                double firstNumber = InputConverter.ConvertInputToNumeric(Console.ReadLine());
                Console.WriteLine("Enter  your Second number then press Enter:");
                double secondNumber = InputConverter.ConvertInputToNumeric(Console.ReadLine());
                Console.WriteLine("Enter operation like + or add number then press Enter:");
                string operation = Console.ReadLine();

                double result = CalculatorEngine.Calculate(operation, firstNumber, secondNumber);
                StringBuilder outputMessage= new StringBuilder();
                Console.WriteLine(result);

            }
            catch (Exception ex)
            {
                // Normally, we'd log this error to a file.
                Console.WriteLine(ex.Message);
            }

        }
    }
}