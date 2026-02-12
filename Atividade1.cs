
using System.Xml.Serialization; 
using System;

float numero1, numero2,  numero3, resultado;


console.writeline("Digite o primeiro número:");
numero1 = Convert.toint32(console.readline());
console.writeline("Digite o seugndo número:");
numero2 = Convert.toint32(console.readline());
console.writeline("Digite o terceiro número:");
numero3 = Convert.toint32(console.readline());

resultado = numero1 + numero2 +numero3 /3;

console.writeline("A média é " +resultado);