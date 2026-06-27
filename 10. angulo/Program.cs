using System;

class program
{
    static void Main()
    {
        int angulo;

        Console.Write("entra un angulo: ");
        angulo = int.Parse(Console.ReadLine());

        if (angulo < 90)
            Console.WriteLine("El angulo es agudo.");
        else if (angulo == 90)
            Console.WriteLine("El angulo es recto.");
        else if (angulo > 90 && angulo < 180)
            Console.WriteLine("El angulo es obtuso.");
        else if (angulo == 180)
            Console.WriteLine("El angulo es llano.");
        else
            Console.WriteLine("El angulo es invalido.");

    }
}