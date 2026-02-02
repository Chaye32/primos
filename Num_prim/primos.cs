using System;

public class VerificadorPrimos
{
    // Función para verificar si un número es primo
    public static bool EsPrimo(int numero)
    {
        // Los números menores o iguales a 1 no son primos.
        if (numero <= 1)
        {
            return false;
        }
        // El 2 es el único número par primo.
        if (numero == 2)
        {
            return true;
        }
        // Si es par y no es 2, no es primo.
        if (numero % 2 == 0)
        {
            return false;
        }
        // Comprobar divisores impares desde 3 hasta la raíz cuadrada del número.
        var limite = (int)Math.Floor(Math.Sqrt(numero));
        for (int i = 3; i <= limite; i += 2)
        {
            if (numero % i == 0)
            {
                return false;
            }
        }
        // Si no se encontraron divisores, es primo.
        return true;
    }

    // Función que encuentra el menor de tres números y evalúa si es primo.
    public static void EvaluarMenorYVerificarPrimo(int a, int b, int c)
    {
        // Encontrar el número menor.
        int menor = Math.Min(a, Math.Min(b, c));

        Console.WriteLine($"El número menor de ({a}, {b}, {c}) es: {menor}");

        // Evaluar si el número menor es primo.
        if (EsPrimo(menor))
        {
            Console.WriteLine($"El número {menor} es primo.");
        }
        else
        {
            Console.WriteLine($"El número {menor} no es primo.");
        }
    }

    public static void Main(string[] args)
    {
        int num1, num2, num3;

        Console.WriteLine("Por favor, introduce el primer número:");
        while (!int.TryParse(Console.ReadLine(), out num1))
        {
            Console.WriteLine("Entrada inválida. Por favor, introduce un número entero.");
        }

        Console.WriteLine("Por favor, introduce el segundo número:");
        while (!int.TryParse(Console.ReadLine(), out num2))
        {
            Console.WriteLine("Entrada inválida. Por favor, introduce un número entero.");
        }

        Console.WriteLine("Por favor, introduce el tercer número:");
        while (!int.TryParse(Console.ReadLine(), out num3))
        {
            Console.WriteLine("Entrada inválida. Por favor, introduce un número entero.");
        }

        EvaluarMenorYVerificarPrimo(num1, num2, num3);
    }
}
