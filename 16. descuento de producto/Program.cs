using System;

class program
{
    static void Main()
    {
        float precio, descuento, precio_final;


        Console.Write("Ingrese el precio del producto: ");
        precio = float.Parse(Console.ReadLine());

        if (precio > 50 && precio < 100)
        {
            descuento = precio * 0.05f;
            precio_final = precio - descuento;
            Console.WriteLine($"El precio final con descuento del 5% es: {precio_final}");
        }
        else if (precio > 100)
        {
            descuento = precio * 0.10f;
            precio_final = precio - descuento;
            Console.WriteLine($"El precio final con descuento de 10% es: {precio_final}");
        }

        else
        {
            Console.WriteLine("No hay descuento para este producto.");
        }

    }
}