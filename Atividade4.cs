using System;

class Atividade1
{
    static void Main()
    {
        double num1, num2;
        int opc;
        double result;

        Console.WriteLine("Digite o número 1:");
        num1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite o número 2:");
        num2 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a opção [1] para adição");
        Console.WriteLine("Digite a opção [2] para subtração");
        Console.WriteLine("Digite a opção [3] para multiplicação");
        Console.WriteLine("Digite a opção [4] para divisão");
        opc = int.Parse(Console.ReadLine());

        switch (opc)
        {
            case 1:
                result = num1 + num2;
                Console.WriteLine("O resultado é " + result);
                break;

            case 2:
                result = num1 - num2;
                Console.WriteLine("O resultado é " + result);
                break;

            case 3:
                result = num1 * num2;
                Console.WriteLine("O resultado é " + result);
                break;

            case 4:
                if (num2 != 0)
                {
                    result = num1 / num2;
                    Console.WriteLine("O resultado é " + result);
                }
                else
                {
                    Console.WriteLine("Não é possível dividir por zero!");
                }
                break;

            default:
                Console.WriteLine("Este dígito não é uma opção válida!");
                break;
        }
    }
}
