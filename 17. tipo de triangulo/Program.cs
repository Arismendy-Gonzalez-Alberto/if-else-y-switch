using System;

class program
{ 
static void Main()
    { 
    int l1, l2, l3;

        Console.Write("Ingrese la longitud del lado 1: ");
        l1 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese la longitud del lado 2: ");
        l2 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese la longitud del lado 3: ");
        l3 = int.Parse(Console.ReadLine());

        if (l1 == l2 && l1 == l3 && l2 == l3)
            Console.WriteLine("el tirngulo es equilatero");

        else if (l1 == l2 || l1 == l3 || l2 == l3)
            Console.WriteLine("el triangulo es isosceles");

        else
            Console.WriteLine("el triangulo es escaleno");
    }
}