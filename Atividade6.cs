using System;

class Atividade1
{
    static void Main()
    {
        double num1;
        int opc;

        Console.WriteLine("Digite a temperatura em Celsius:");
        num1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite [1] para converter para Fahrenheit");
        Console.WriteLine("Digite [2] para converter para Kelvin");
        opc = int.Parse(Console.ReadLine());

        switch (opc)
        {
            case 1:
                Console.WriteLine("A temperatura em Fahrenheit é " + ((num1 * 9 / 5) + 32));
                break;

            case 2:
                Console.WriteLine("A temperatura em Kelvin é " + (num1 + 273.15));
                break;

            default:
                Console.WriteLine("Este dígito não é uma opção válida");
                break;
        }
    }
}
