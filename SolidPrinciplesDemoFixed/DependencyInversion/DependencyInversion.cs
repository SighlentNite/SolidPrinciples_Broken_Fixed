namespace SolidPrinciplesDemoFixed.DependencyInversion
{
    interface Notifier
    {
        public void alertWeatherConditions(string weatherDescription);
    }

    class WeatherTracker
    {
        private string currentConditions;
        private Notifier notifier;

        public WeatherTracker(Notifier notifier)
        {
            this.notifier = notifier;
        }

        public void setCurrentConditions(string weatherDescription)
        {
            currentConditions = weatherDescription;
            notifier.alertWeatherConditions("It is " + weatherDescription);
        }
    }

    class Emailer : Notifier
    {
        private void DoSomethingEmaily()
        {

        }

        public void alertWeatherConditions(string weatherDescription)
        {
            Console.WriteLine("Email sent: " + weatherDescription);
        }
    }

    class SMS : Notifier
    {
        public void alertWeatherConditions(string weatherDescription)
        {
            Console.WriteLine("SMS sent: " + weatherDescription);
        }
    }
}