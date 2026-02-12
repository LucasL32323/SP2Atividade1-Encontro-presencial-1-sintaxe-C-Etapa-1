
using System.Xml.Serialization; 
using System;

float numero1, numero2,  numero3, resultado;




console.writeline("Digite a temperatura em Celsius:");
numero1 = convert.toint32(console.readline());

resultado = (numero1 * 9 /5)+32;
console.writeline("A temperatura em Fahrenheit é " +resultado);



