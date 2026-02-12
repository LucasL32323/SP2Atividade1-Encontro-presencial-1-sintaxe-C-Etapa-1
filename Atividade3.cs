
using System.Xml.Serialization; 
using System;

float nota1, nota2,  nota3, resultado;
char nome;



console.writeline("Digite seu nome");
nome = convert.tochar(console.readline());
console.writeline("Digite a primeira nota:");
numero1 = convert.toint32(console.readline());
console.writeline("Digite a segunda nota:");
numero2 = convert.toint32(console.readline());
console.writeline("Digite a terceira nota");
numero3 = convert.toint32(console.readline());

resultado = (nota1+ nota2 + nota3)/3;

if (resultado <=5 )

{
    console.writeline("Olá {nome},"+nome"sua nota é {resultado}"+resultado" e você está reprovado");
}

else
{
    console.writeline("Olá {nome}"+nome" Sua nota é {resultado}"+resultado" e você está aprovado");
    
}



