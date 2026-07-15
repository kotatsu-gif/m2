using System;

class Program
{
    static void Main()
    {
        int[] numeros = { 10, 25, 33, 47, 52 };

        Console.WriteLine("Lista de números:");
        foreach (int n in numeros)
        {
            Console.WriteLine(n);
        }
    }
}