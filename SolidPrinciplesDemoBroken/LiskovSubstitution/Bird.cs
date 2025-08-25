namespace SolidPrinciplesDemoBroken.LiskovSubstitution
{
    abstract class Bird
    {
        public abstract void Move();
    }

    class FlyingBird : Bird
    {
        public override void Move()
        {
            Console.WriteLine($"{nameof(FlyingBird)} fly");
        }
    }

    class Penguin : Bird
    {
        public override void Move()
        {
            Console.WriteLine($"{nameof(Penguin)} no fly, it swim");
            Console.WriteLine();
        }
    }
}