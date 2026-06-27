using System;

class program
{
    static void Main()
    {
       int turno;
        Console.Write("Ingrese a que hora empieze el turno (0-23): ");
        turno = int.Parse(Console.ReadLine());

        if (turno >= 6 && turno <= 12)
            Console.WriteLine("turno de la mañana");

        else if (turno >= 13 && turno <= 20)
            Console.WriteLine("turno de la tarde");

        else if (turno >= 21 && turno <= 24)
            Console.WriteLine("turno de la noche");

        else if (turno >= 0 && turno <= 5)
            Console.WriteLine("turno de la madrugada");

        else
            Console.WriteLine("Hora no valida");

    }
}