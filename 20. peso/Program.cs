using System;

class program
{
    static void Main()
    {
        float peso, altura, imc;

        Console.Write("Ingrese el peso en kilogramos: ");
        peso = float.Parse(Console.ReadLine());

        Console.Write("Ingrese la altura en pies: ");
        altura = float.Parse(Console.ReadLine());

        imc = peso / (altura * altura);
        if (altura <= 0 && peso <= 0)
        {
            Console.WriteLine("La altura y el peso debe ser mayor que cero.");
            return;
        }

        else if (imc < 18.5)
            Console.WriteLine($"Su peso es {imc} y esta bajo de peso");
        else if (imc >= 18.5 && imc <= 24.9)
            Console.WriteLine($"Su peso es {imc} y esta en un peso normal");
        else if (imc >= 25 && imc <= 29.9)
            Console.WriteLine($"Su peso es {imc} y esta en sobrepeso");
        else if (imc >= 30)
            Console.WriteLine($"Su peso es {imc} y esta en obesidad");
    }
}