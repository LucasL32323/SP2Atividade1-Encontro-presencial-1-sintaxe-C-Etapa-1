

using System.Xml.Serialization; 
using System;

double num1,num2;

console.writeline("Digite a temperatura em Celsius:");
num1 = convert.toint32(console.readlne());

console.writeline("Digite [1] para converter para Fahrenheit");
console.writeline("Digite [2] para converter para Kelvin");
console.writeline("");
int opc = convert.toint32(console.readline());

switch (opc)
{
    case 1:
    console.writeline("A temperatura em Fahrenheit é" +((num1 * 9/5)+32));
    break;

    case 2:
    console.writeline("A temperatura em Kelvin é " + (num1 + 273.15));
    break;

    default:
    console.writeline("Este digito não é uma opção válida");
    break;

}