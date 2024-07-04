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
            #region SRP
            //Program Start
            //Welcome
            Console.WriteLine("Welcome. This is the tutorial start.");
            Console.WriteLine("Please enter a line of text");
            var input = Console.ReadLine();
            // Single Responsibility Principle
            //Prepare then print report.
            var reportPreparer = new ReportPreparation();
            var reportPrinter = new ReportPrinter();

            var report = reportPreparer.PrepareReport(input);
            reportPrinter.PrintReport(report);

            Console.WriteLine("Single Responsibility complete -> enter for next");
            Console.ReadLine();
            Console.Clear();
            #endregion

            #region OC
            // Open/Closed Principle
            //Calculate the area of a circle. Then the area of a square.
            var areaCalculator = new AreaCalculator();
            Console.WriteLine($"Area of Circle: {areaCalculator.CalculateArea(new Circle { Radius = 5 })}");
            Console.WriteLine($"Area of Square: {areaCalculator.CalculateArea(new Square { Side = 5 })}");

            Console.WriteLine("Open Close complete -> enter for next");
            Console.ReadLine();
            Console.Clear();
            #endregion

            #region LS

            // Liskov Substitution Principle
            Console.WriteLine("Birds do different things now");
            Console.WriteLine("Flying bird first...");
            FlyingBird flyingBird = new FlyingBird();
            flyingBird.Move();
            Console.WriteLine("then the penguin...");
            Penguin penguin = new Penguin();
            penguin.Move();

            Console.WriteLine("Now the penguin doesn't just fly");
            Console.WriteLine("Liskov Substitution complete -> enter for next");
            Console.ReadLine();
            Console.Clear();
            #endregion

            #region IS
            // Interface Segregation Principle
            var multifunctionPrinter = new MultifunctionPrinter();
            multifunctionPrinter.Print();
            multifunctionPrinter.Scan();
            multifunctionPrinter.Fax();

            Console.WriteLine("Interface Segregation complete -> enter for next");
            Console.ReadLine();
            Console.Clear();
            #endregion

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