using SolidPrinciplesDemoFixed.SingleResponsibility;
using SolidPrinciplesDemoFixed.OpenClosed;
using SolidPrinciplesDemoFixed.LiskovSubstitution;
using SolidPrinciplesDemoFixed.InterfaceSegregation;
using SolidPrinciplesDemoFixed.DependencyInversion;


namespace SolidPrinciplesDemoFixed
{
    class Program
    {
        static void Main(string[] args)
        {

            #region DI
            // Dependency Inversion Principle
            Console.WriteLine("DI start");
            Console.WriteLine("Enter the weather conditions(rainy)");
            var weatherConditions = Console.ReadLine();

            Console.WriteLine("Press 1 for SMS, 2 for email");
            var notificationType = Console.ReadLine();
            Console.WriteLine("to save on validation anything other than 2 is an email");

            Notifier notifier = Convert.ToInt32(notificationType) == 1 ? new SMS() : new Emailer();

            var weatherTracker = new WeatherTracker(notifier);
            weatherTracker.setCurrentConditions(weatherConditions);
            Console.WriteLine("Dependency Inversion complete -> enter for next");
            Console.ReadLine();
            Console.Clear();
            #endregion
        }
    }
}