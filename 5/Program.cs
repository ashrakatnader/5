using System;

namespace FoodEnumTask
{
    class Program
    {
        enum Food
        {
            Pizza,
            Burger,
            Salad
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter  (Pizza, Burger, Salad):");
            string input = Console.ReadLine();
            if (Enum.TryParse<Food>(input, true, out Food result))
            {
                Console.WriteLine($"You chose: {result}");
            }
            else
            {
                Console.WriteLine("That food is not on the menu!");
            }

            Console.ReadKey();
        }
    }
}