
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        string n = Console.ReadLine();
        Console.Write("Введите a: ");
        char a = Console.ReadLine()[0];
        Console.Write("Введите b: ");
        char b = Console.ReadLine()[0];

        int c2 = -1, c5 = -1;

        for (int i = 0; i < n.Length; i++)
        {
            if (n[i] == a && c2 == -1) c2 = i;
            if (n[i] == b && c5 == -1) c5 = i;
        }
        if (c2 > c5)
            Console.WriteLine($"{a} Pravee");
        if (c2 < c5)
            Console.WriteLine($"{b} Pravee");
    }
}