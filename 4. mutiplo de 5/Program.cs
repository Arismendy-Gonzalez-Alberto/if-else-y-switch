using System;

class program
{
    static void Main()
    {
        int num;

        Console.Write("entra un numero: ");
        num = int.Parse(Console.ReadLine());

        if (num % 5 == 0)
            Console.WriteLine("El numero es multiplo de 5.");

        else
            Console.WriteLine("El numero no es multiplo de 5.");
    }
}