using System;

namespace OperationsApp
{
    internal class PerformOperations
    {
        public void getUserChoices()
        {
            // loops until user chooses to exit
            while (true)
            {
                int choice = getIntInput("Choose an option:\n1. Convert Celsius to Fahrenheit\n2. Convert Fahrenheit to Celsius\n3. Exit", "Please choose 1 or 2");

                switch (choice)
                {
                    // convert celsius to fahrenheit, print result, and break to show menu again
                    case 1:
                        double celsius = getDoubleInput("Enter temperature in Celsius:", "Please enter a valid number");
                        double fahrenheit = OperationsLibrary.TemperatureConverter.CelsiusToFahrenheit(celsius);
                        Console.WriteLine($"{celsius}°C is {fahrenheit}°F");
                        break;
                    // convert fahrenheit to celsius, print result, and break to show menu again
                    case 2:
                        double fahrenheitInput = getDoubleInput("Enter temperature in Fahrenheit:", "Please enter a valid number");
                        double celsiusOutput = OperationsLibrary.TemperatureConverter.FahrenheitToCelsius(fahrenheitInput);
                        Console.WriteLine($"{fahrenheitInput}°F is {celsiusOutput}°C");
                        break;
                    // exit the program
                    case 3:
                        return;
                    // handle invalid choicess
                    default:
                        Console.WriteLine("Invalid choice. Please choose 1, 2, or 3.");
                        break;
                }
            }
        }

        static int getIntInput(String prompt, string errorMessage)
        {
            // loops until user enters a valid integer
            while (true)
            {
                Console.WriteLine(prompt);
                String input = Console.ReadLine();
                if (int.TryParse(input, out int result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine(errorMessage);
                }
            }
        }

        static double getDoubleInput(String prompt, string errorMessage)
        {
            // loops until user enters a valid double
            while (true)
            {
                Console.WriteLine(prompt);
                String input = Console.ReadLine();
                if (double.TryParse(input, out double result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine(errorMessage);
                }
            }
        }

    }
}
