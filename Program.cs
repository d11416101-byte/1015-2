namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        public bool CanWinNim(int n)
        {
            if ((n % 4) == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }




}
