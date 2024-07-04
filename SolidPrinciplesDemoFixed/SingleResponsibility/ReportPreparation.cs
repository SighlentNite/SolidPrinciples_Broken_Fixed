namespace SolidPrinciplesDemoFixed.SingleResponsibility
{
    class ReportPreparation
    {
        public string PrepareReport(string input)
        {
            var report = "Report Prepared: " + input;
            return report;
        }
    }
}