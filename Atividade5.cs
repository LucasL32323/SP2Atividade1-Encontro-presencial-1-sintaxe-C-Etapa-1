

using System.Xml.Serialization; 
using System;
 
double real;
int opc;



console.writeline("Digite o valor em reais");
real = convert.toint32(console.readline());

console.writeline("Digite [1] para converter para dólar");
console.writeline("Digite [2] para converter para euro");
console.writeline("Digite [3] para converter para peso ");
console.writeline("Digite [4] para converter para yen");
console.writeline("");
opc = convert.toint32(console.readline());

switch (opc)
{
case 1:
console.writeline("A conversão ficará no valor de:" +real*5);
break;

case 2:
console.writeline("A conversão ficará no valor de:" +real*6 );
break;

case 3:
console.writeline("A conversão ficará no valor de:" +real/5);
break;

case 4:
console.writeline("A conversão ficará no valor de:" +real*7);
break;




default:
console.writeline("Este digito não é uma opção");
break;






}
