using System;

class program
{
    static void Main()
    {
        int num;

        Console.Write("entra un numero: ");
        num = int.Parse(Console.ReadLine());

        if (num % 2 == 0)
            Console.WriteLine("El numero es par.");

        else
            Console.WriteLine("El numero es impar.");
    }