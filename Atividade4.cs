

using System.Xml.Serialization; 
using System;

float num1, num2;
int opc;

float result1, result2, result3, result4;

result1 = num1+num2;
result2 = num1-num2;
result3 = num1*num2;
result4 = num1/num2;


console.writeline("Digite o  número 1");
num1 = converttoint32(console.readline());
console.writeline("Digite o número 2");
num 2 = convertoint32(console.readline());

console.writeline("Digite a opção [1] para adição");
console.writeline("Digite a opção [2] para subtração");
console.writeline("Digite a opção [3] para multiplicação");
console.writeline("Digite a opção [4] para divisão");
console.writeline("");
opc = converttoint32(console.readline());

switch (opc)
{

case 1:
console.writeline("O resultado é {0}" ,result1);
break;

case 2:
console.writeline("O resultado é {0}" ,result2);
break;

case 3:
console.writeline("O resultado é {0}" ,result3;);
break;

case 4:
console.writeline("O resultado é {0} ",result4);
break;

default:
console.writeline("Este digito não é uma opção válida!");
break;





}
