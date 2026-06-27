using System;

class program
{
    static void Main()
    {

        float salario;

        Console.Write("Ingrese el salario mensual: ");
        salario = float.Parse(Console.ReadLine());

        if (salario < 10000)
            Console.WriteLine("El salario es bajo y no paga impuestos");
        else if (salario >= 10000 && salario < 30000)
            Console.WriteLine("El salario es medio y paga impuestos del 10%");
        else if (salario > 30000)
            Console.WriteLine("El salario es alto y paga impuestos del 20%");
    }
}