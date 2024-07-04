namespace SolidPrinciplesDemoFixed.LiskovSubstitution
{
    abstract class Bird
    {
        public abstract void Move();
    }

    class FlyingBird : Bird
    {
        public override void Move()
        {
            Console.WriteLine("Bird is flying");
        }
    }

    class Penguin : Bird
    {
        public override void Move()
        {
            Console.WriteLine("Penguin is swimming");
        }
    }
}