using System;

namespace OperationsLibrary
{
    public class TemperatureConverter
    {
        public static double CelsiusToFahrenheit(double celsius)
        {
            return toFixed(celsius * 9 / 5 + 32);

        }
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return toFixed((fahrenheit - 32) * 5 / 9);
        }
        private static double toFixed(double value)
        {
            double temp = Math.Floor(value * 100);
            return temp / 100;
        }

    }
}