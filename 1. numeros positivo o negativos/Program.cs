using System;

class Program
{
    static void Main()
    {
        int num;

        Console.Write("Ingrese un numero: ");
        num = int.Parse(Console.ReadLine());

        if (num > 0)
            Console.WriteLine("El numero es positivo.");

        else if (num < 0)
            Console.WriteLine("El numero es negativo.");

        else
            Console.WriteLine("El numero es cero.");
    }
}