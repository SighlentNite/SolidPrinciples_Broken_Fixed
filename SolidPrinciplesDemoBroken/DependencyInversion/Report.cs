using SolidPrinciplesExamples.Fixed.DependencyInversion;

namespace SolidPrinciplesDemoBroken.DependencyInversion
{
    class WeatherTracker
    {
        private string currentConditions;
        private Emailer emailer;

        public WeatherTracker()
        {
            emailer = new Emailer();
        }

        public void setCurrentConditions(string weatherDescription)
        {
            currentConditions = weatherDescription;
            emailer.sendEmail("It is " + weatherDescription);
        }
    }

    class Emailer
    {
        public void sendEmail(string message)
        {
            Console.WriteLine("Email sent: " + message);
        }
    }
}