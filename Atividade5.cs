using System;

class Atividade1
{
    static void Main()
    {
        double real;
        int opc;
        double convertido;

        Console.WriteLine("Digite o valor em reais:");
        real = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite [1] para converter para dólar");
        Console.WriteLine("Digite [2] para converter para euro");
        Console.WriteLine("Digite [3] para converter para peso");
        Console.WriteLine("Digite [4] para converter para yen");
        opc = int.Parse(Console.ReadLine());

        switch (opc)
        {
            case 1:
                convertido = real / 5.0;
                Console.WriteLine("A conversão ficará no valor de: " + convertido);
                break;

            case 2:
                convertido = real / 6.0;
                Console.WriteLine("A conversão ficará no valor de: " + convertido);
                break;

            case 3:
                convertido = real * 50.0;
                Console.WriteLine("A conversão ficará no valor de: " + convertido);
                break;

            case 4:
                convertido = real * 30.0;
                Console.WriteLine("A conversão ficará no valor de: " + convertido);
                break;

            default:
                Console.WriteLine("Este dígito não é uma opção válida!");
                break;
        }
    }
}
