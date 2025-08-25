using SolidPrinciplesDemoBroken.SingleResponsibility;
using SolidPrinciplesDemoBroken.OpenClosed;
using SolidPrinciplesDemoBroken.LiskovSubstitution;
using SolidPrinciplesDemoBroken.InterfaceSegregration;
using SolidPrinciplesDemoBroken.DependencyInversion;

namespace SolidPrinciplesDemoBroken
{
    class Program
    {
        static void Main(string[] args)
        {
            #region IS
            // Interface Segregation Principle Violation
            var multifunctionPrinter = new MultifunctionPrinter();
            multifunctionPrinter.Print();
            multifunctionPrinter.Scan();
            multifunctionPrinter.Fax();

            Console.WriteLine("Interface Segregation complete -> enter for next");
            Console.ReadLine();
            Console.Clear();
            #endregion

            #region DI
            // Dependency Inversion Principle Violation
            Console.WriteLine("DI start");
            Console.WriteLine("Enter the weather conditions(rainy)");
            var weatherConditions = Console.ReadLine();
            var weatherTracker = new WeatherTracker();
            weatherTracker.setCurrentConditions(weatherConditions);
            Console.WriteLine("Dependency Inversion complete -> enter for next");
            Console.ReadLine();
            Console.Clear();
            #endregion
        }
    }
}