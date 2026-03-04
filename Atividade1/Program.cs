using System;

class Program
{
    static void Main()
    {
        double numero1, numero2, numero3, resultado;

        Console.WriteLine("Digite o primeiro número:");
        numero1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite o segundo número:");
        numero2 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite o terceiro número:");
        numero3 = double.Parse(Console.ReadLine());

        resultado = (numero1 + numero2 + numero3) / 3;

        Console.WriteLine("A média é " + resultado);
    }
}
