using System;

class program
{
    static void Main()
    {
        int nota;
        Console.Write("entra una nota: ");
        nota = int.Parse(Console.ReadLine());

        if (nota < 0)
            Console.WriteLine("La nota no es valida");

        else  if (nota >= 100)
            Console.WriteLine("Aprobado");

        else 
            Console.WriteLine("Reprobado");

    }
}