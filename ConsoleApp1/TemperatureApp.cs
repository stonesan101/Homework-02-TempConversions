using OperationsApp;

namespace ConsoleApp1
{
    internal class TemperatureApp
    {
        static void Main(string[] args)
        {
            PerformOperations tempConversion = new PerformOperations();
            tempConversion.getUserChoices();
        }
    }
}
