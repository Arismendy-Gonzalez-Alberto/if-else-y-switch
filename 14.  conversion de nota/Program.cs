using System;

class program
{
    static void Main()
    {
        float nota;

        Console.WriteLine("Ingrese la nota del estudiante: ");
        nota = float.Parse(Console.ReadLine());

        if (nota >= 90)
            Console.WriteLine("La calificación es A");

        else if (nota >= 80)
            Console.WriteLine("La calificación es B");

        else if (nota >= 70)
            Console.WriteLine("La calificación es C");

        else if (nota >= 60)
            Console.WriteLine("La calificación es D");

        else
            Console.WriteLine("La calificación es F");
    }
}