using Microsoft.VisualStudio.TestTools.UnitTesting;
using OperationsLibrary;

namespace OperationsUnitTesting
{
    [TestClass]
    public class TemperatureUnitTesting
    {
        [TestMethod]
        public void CelsiusToFahrenheitPass()
        {
            int inputCelsius = 0;
            double expectedFahrenheit = 32.0;
            double actualFahrenheit = TemperatureConverter.CelsiusToFahrenheit(inputCelsius);
            Assert.AreEqual(expectedFahrenheit, actualFahrenheit, $"Expected: {expectedFahrenheit}, but got: {actualFahrenheit}");
        }

        [TestMethod]
        public void CelsiusToFahrenheitFail()
        {
            double inputCelsius = 32.0;
            double expectedFahrenheit = 0.0;
            double actualFahrenheit = TemperatureConverter.CelsiusToFahrenheit(inputCelsius);
            Assert.AreNotEqual(expectedFahrenheit, actualFahrenheit, $"Expected: {expectedFahrenheit}, but got: {actualFahrenheit}");
        }

        [TestMethod]
        public void FahrenheitToCelsiusPass()
        {
            int inputFahrenheit = 32;
            double expectedCelsius = 0.0;
            double actualCelsius = TemperatureConverter.FahrenheitToCelsius(inputFahrenheit);
            Assert.AreEqual(expectedCelsius, actualCelsius, $"Expected: {expectedCelsius}, but got: {actualCelsius}");
        }

        [TestMethod]
        public void FahrenheitToCelsiusFail()
        {
            int inputFahrenheit = 0;
            double expectedCelsius = 32.0;
            double actualCelsius = TemperatureConverter.FahrenheitToCelsius(inputFahrenheit);
            Assert.AreNotEqual(expectedCelsius, actualCelsius, $"Expected: {expectedCelsius}, but got: {actualCelsius}");
        }
    }
}