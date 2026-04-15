namespace Laba_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Table table = new Table();

            for (int i = 0; i < 5; i++)
            {
                new Philosopher(i, table);
            }
        }
    }
}
