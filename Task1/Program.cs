namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Number of small carpets:");
            int small =int.Parse(Console.ReadLine());
            Console.WriteLine("Number of Large carpets:");
            int large = int.Parse(Console.ReadLine());
            Console.WriteLine("price per small room :25$");
            Console.WriteLine("price per large room :35$");
            int cost = (25 * small) + (35 * large);
            Console.WriteLine($"cost :{cost:F2}$");
            double tax = cost * .06;
            Console.WriteLine($"Tax:{tax:F2}");
            Console.WriteLine("===============================");
            Console.WriteLine($"Total estimate:{cost+tax}$");
            Console.WriteLine("This estimate is valid for 30 days");
           
        }
    }
}
