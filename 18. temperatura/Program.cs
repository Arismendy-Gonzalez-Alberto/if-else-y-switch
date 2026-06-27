using System;

class program
{
    static void Main()
    {
        int temperatura;

        Console.Write("Ingrese la temperatura en grado Celsius: ");
        temperatura = int.Parse(Console.ReadLine());

        if (temperatura < 0)
            Console.WriteLine("Hace mucho frio");
        else if (temperatura >= 0 && temperatura <= 20)
            Console.WriteLine("clima fresco");
        else if (temperatura >= 21 && temperatura <= 30)
            Console.WriteLine("clima agradable");
        else if (temperatura > 30)
            Console.WriteLine("Hace mucho calor");

    }
}