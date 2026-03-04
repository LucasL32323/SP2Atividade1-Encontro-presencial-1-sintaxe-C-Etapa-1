using System;

class Atividade1
{
    static void Main()
    {
        double numero1, resultado;

        Console.WriteLine("Digite a temperatura em Celsius:");
        numero1 = double.Parse(Console.ReadLine());

        resultado = (numero1 * 9 / 5) + 32;

        Console.WriteLine("A temperatura em Fahrenheit é " + resultado);
    }
}
