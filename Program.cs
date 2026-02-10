namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int nSmall = Convert.ToInt32(Console.ReadLine());
            int nLarge = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Total estimate: {(nSmall*25+nLarge*35)*1.06:C}");
        }
    }
}
