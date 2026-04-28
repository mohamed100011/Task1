using System.Diagnostics.Metrics;

namespace MainTask
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter Your Number Of small Carpets");
            int small = Convert.ToInt32(Console.ReadLine() );

            Console.WriteLine("Enter Your Number Of large Carpets");
            int large = Convert.ToInt32(Console.ReadLine() );

            Console.WriteLine($"Number of small carpets: {small}");
            Console.WriteLine($"Number of large carpets: {large}");

            Console.WriteLine("Price per small room: $25");
            Console.WriteLine("Price per large room: $35");

            Console.WriteLine($"Cost Is {small * 25 + large * 35}");
            double cost = small * 25 + large * 35;
            double tax = cost * 0.06;

            Console.WriteLine($"Tax: $6.6{tax}");
            Console.WriteLine($"Cost : {tax + cost}");
        }
    }
}
