using System;

class Program
{
    static void Main()
    {
        Console.Write("Masukkan bilangan: ");
        string input = Console.ReadLine()!;

        int number;

        // validasi input
        if (int.TryParse(input, out number))
        {
            if (number % 2 == 0)
            {
                Console.WriteLine($"{number} adalah bilangan genap.");
            }
            else
            {
                Console.WriteLine($"{number} adalah bilangan ganjil.");
            }
        }
        else
        {
            Console.WriteLine("Input bukan bilangan bulat.");
        }
    }
}
