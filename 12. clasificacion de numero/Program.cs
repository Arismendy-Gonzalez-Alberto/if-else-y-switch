using System;

class program
{
    static void Main()
    {
        int num1, num2, num3;
        Console.Write("entra un numero: ");
        num1 = int.Parse(Console.ReadLine());

        Console.Write("entra otro numero: ");
        num2 = int.Parse(Console.ReadLine());

        Console.Write("entra otro numero: ");
        num3 = int.Parse(Console.ReadLine());

        if (num1 > 0 && num2 > 0 && num3 > 0)
            Console.WriteLine("Los tres numeros son positivos.");

        else if (num1 < 0 && num2 < 0 && num3 < 0)
            Console.WriteLine("Los tres numeros son negativos."); 

        else if (num1 == 0 || num2 == 0 || num3 == 0)
            Console.WriteLine("Al menos uno de los numeros es cero.");

        else
            Console.WriteLine("Los numeros son mixtos.");
    }
}