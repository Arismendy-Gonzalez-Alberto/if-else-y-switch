using System;

class program
{
    static void Main()
    {
        int year;

        Console.Write("entra un año: ");
        year = int.Parse(Console.ReadLine());

        if(year % 4 == 0 && year % 100 != 0 || year % 400 == 0)
            Console.WriteLine("El año es bisiesto.");
        else
            Console.WriteLine("El año no es bisiesto.");
    }
}