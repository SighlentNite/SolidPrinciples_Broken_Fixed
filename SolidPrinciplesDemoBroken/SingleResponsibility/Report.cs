namespace SolidPrinciplesDemoBroken.SingleResponsibility
{
    class Report
    {
        public void PrepareAndPrintReport(string input)
        {
            // Prepare report
            var report = "Report Prepared: " + input;

            // Print report
            Console.WriteLine("Report Printing");
            Console.WriteLine("Report contained...");
            Console.WriteLine(report);
            Console.WriteLine("Printing done!");
        }
    }
}