namespace SolidPrinciplesDemoBroken.InterfaceSegregration
{
    interface IMultifunctionDevice
    {
        void Print();
        void Scan();
        void Fax();
    }

    class MultifunctionPrinter
    {
        public void Print()
        {
            Console.WriteLine("Printing");
        }

        public void Scan()
        {
            Console.WriteLine("Scanning");
        }

        public void Fax()
        {
            Console.WriteLine("Faxing");
        }
    }
}