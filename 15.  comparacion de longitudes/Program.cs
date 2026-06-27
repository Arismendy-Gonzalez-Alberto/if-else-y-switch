using System;

class program
{
    static void Main()
    {
        float c1, c2, h;

        Console.Write("Ingrese la longitud del cateto 1: ");
        c1 = float.Parse(Console.ReadLine());

        Console.Write("Ingrese la longitud del cateto 2: ");
        c2 = float.Parse(Console.ReadLine());

        Console.Write("Ingrese la longitud de la hipotenusa: ");
        h = float.Parse(Console.ReadLine());

        if (c1 + c2 > h)
            Console.WriteLine("se puede formar un triangulo con las longitudes dadas.");

        else
            Console.WriteLine("no se puede formar un triangulo con las longitudes dadas.");
    }
}