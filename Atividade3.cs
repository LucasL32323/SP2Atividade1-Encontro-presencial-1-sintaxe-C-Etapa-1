using System;

class Atividade1
{
    static void Main()
    {
        string nome;
        double nota1, nota2, nota3, resultado;

        Console.WriteLine("Digite seu nome:");
        nome = Console.ReadLine();

        Console.WriteLine("Digite a primeira nota:");
        nota1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a segunda nota:");
        nota2 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a terceira nota:");
        nota3 = double.Parse(Console.ReadLine());

        resultado = (nota1 + nota2 + nota3) / 3;

        if (resultado <= 5)
        {
            Console.WriteLine($"Olá {nome}, sua média é {resultado} e você está REPROVADO.");
        }
        else
        {
            Console.WriteLine($"Olá {nome}, sua média é {resultado} e você está APROVADO.");
        }
    }
}
