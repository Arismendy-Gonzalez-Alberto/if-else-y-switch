using System;

class program
{
    static void Main()
    {
        int num1, num2;
        Console.Write("entra un numero: ");
        num1 = int.Parse(Console.ReadLine());

        Console.Write("entra otro numero: ");
        num2 = int.Parse(Console.ReadLine());

        if (num1 > num2)
            Console.WriteLine("El primer numero es mayor.");

        else if (num1 < num2)
            Console.WriteLine("El segundo numero es mayor.");

        else
            Console.WriteLine("Los numeros son iguales.");
    }
}