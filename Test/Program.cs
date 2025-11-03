namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> queue = new Queue<string>();

            string input = Console.ReadLine();

            queue.Enqueue(input);

            queue.Peek();

        }
    }
}
