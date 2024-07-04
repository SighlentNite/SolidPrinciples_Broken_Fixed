using SolidPrinciplesDemoBroken.SingleResponsibility;
using SolidPrinciplesDemoBroken.OpenClosed;
using SolidPrinciplesDemoBroken.LiskovSubstitution;
using SolidPrinciplesDemoBroken.InterfaceSegregration;
using SolidPrinciplesDemoBroken.DependencyInversion;

namespace SolidPrinciplesDemoBroken
{
    class Program
    {
        static void Mai1n(string[] args)
        {
            #region SRP
            //Program Start
            //Welcome
            Console.WriteLine("Welcome. This is the tutorial start.");
            Console.WriteLine("Please enter a line of text");
            var input = Console.ReadLine();

            // Single Responsibility Principle Violation
            var report = new Report();
            report.PrepareAndPrintReport(input);

            Console.WriteLine("Single Responsibility complete -> enter for next");
            Console.ReadLine();
            Console.Clear();
            #endregion

            #region OC
            Console.WriteLine("Ignore validation. lets just assume numbers");
            Console.Write("Please enter the value for the Radius of the circle:");
            var circleRadiusString = Console.ReadLine();
            var circleRadius = Convert.ToInt32(circleRadiusString);

            Console.WriteLine("");
            Console.Write("Thanks, now the value for the radius of the square:");
            var squareRadiusString = Console.ReadLine();
            var squareRadius = Convert.ToInt32(squareRadiusString);

            Console.WriteLine("Calculating!");
            // Open/Closed Principle Violation
            var areaCalculator = new AreaCalculator();
            Console.WriteLine($"Area of Circle: {areaCalculator.CalculateArea(new Circle { Radius = circleRadius })}");
            Console.WriteLine($"Area of Square: {areaCalculator.CalculateArea(new Square { Side = squareRadius })}");

            Console.WriteLine("Open Close complete -> enter for next");
            Console.ReadLine();
            Console.Clear();
            #endregion

            #region LS

            // Liskov Substitution Principle Violation
            Bird bird = new Bird();
            bird.Fly();

            Console.WriteLine("But what if we make Penguin. And go Penguin.Fly?");
            Console.WriteLine("Liskov Substitution complete -> enter for next");
            Console.ReadLine();
            Console.Clear();
            #endregion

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