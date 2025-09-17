using System;
namespace Inlämning_uppgift_2._3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många dagar vill du hyra bilen?");
            int dagar = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur många kilometer ska du köra?");
            int kilometer = int.Parse(Console.ReadLine());

            //Räknar ut summan av priset för antal dagar, antal kilometer och startavgiften. Räknar även bort kostnaden för första dagen då kostnaden endast gäller extra dagar.
            int summa = (dagar * 500) + kilometer + 300 - 500;
            Console.WriteLine($"Din totalkostnad blir {summa}");
        }
    }
}