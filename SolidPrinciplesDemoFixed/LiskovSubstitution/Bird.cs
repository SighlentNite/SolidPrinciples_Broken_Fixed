namespace SolidPrinciplesDemoFixed.LiskovSubstitution
{
    abstract class Bird
    {
        public abstract void Move();
        public virtual void Speak()
        {
            Console.WriteLine("Squawk");
        }
    }

    class FlyingBird : Bird
    {
        public override void Move()
        {
            Console.WriteLine("Bird is flying");
        }
        public override void Speak()
        {
            Console.WriteLine("flying bird speak");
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