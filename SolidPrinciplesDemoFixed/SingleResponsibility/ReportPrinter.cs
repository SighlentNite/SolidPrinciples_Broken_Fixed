namespace SolidPrinciplesDemoFixed.SingleResponsibility
{
    class ReportPrinter
    {
        public void PrintReport(string report)
        {
            Console.WriteLine("Report Printing");
            Console.WriteLine("Report contained...");
            Console.WriteLine(report);
            Console.WriteLine("Printing done!");
        }
    }
}