using System;

namespace OperationsLibrary
{
    public class TemperatureConverter
    {
        // converts celsius to fahrenheit and rounds to 2 decimal places
        public static double CelsiusToFahrenheit(double celsius)
        {
            return toFixed(celsius * 9 / 5 + 32);
        }
        // converts fahrenheit to celsius and rounds to 2 decimal places
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return toFixed((fahrenheit - 32) * 5 / 9);
        }
        // helper method to round a double to 2 decimal places
        private static double toFixed(double value)
        {
            double temp = Math.Floor(value * 100);
            return temp / 100;
        }

    }
}