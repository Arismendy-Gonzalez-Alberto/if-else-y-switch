using System;

class program
{
    static void Main()
    {
        int edad;

        Console.Write("Ingrese su edad: ");
        edad = int.Parse(Console.ReadLine());

        if(edad >= 60)
            Console.WriteLine("el descuento del 50% se aplica para usted.");

        else
            Console.WriteLine("el descuento del 50% no se puede aplicar (edad insuficiente).");
    }
}