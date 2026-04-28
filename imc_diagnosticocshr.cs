double peso = 0;
double altura = 0;
double imc = 0;
int Opc = 0;

Console.WriteLine("ingrese su Peso (kg): ");
peso = double.Parse(Console.ReadLine());

Console.WriteLine("ingrese su altura:(m): ");
altura = double.Parse(Console.ReadLine());

//calcular el imc
imc = peso / Math.Pow(altura,2);
//Mostrar la informacion del usuario
Console.WriteLine( " su imc es: "+ imc);

if (imc <= 18.5)
    Opc = 1;
else if (imc >= 18.25 && imc <= 24.9)
    Opc = 2;
else if (imc >= 25 && imc <= 29.9)
    Opc = 3;
else if (imc >= 29.9)
    Opc = 4;

switch (Opc)
{
    case 1:
        Console.WriteLine(" bajo peso");
        break;
    case 2:
        Console.WriteLine("Peso normal");
        break;
    case 3:
         Console.WriteLine("Sobrepeso");
        break;
    case 4:
         Console.WriteLine("Obesidad");
        break;
}