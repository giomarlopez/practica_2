Console.WriteLine("*** MENU CALCULADORA ***");
Console.WriteLine(" Menu Operaciones ");
Console.WriteLine(" 1. Suma ");
Console.WriteLine(" 2. Resta ");
Console.WriteLine(" 3. Multiplicacion ");
Console.WriteLine(" 4. Division ");
Console.WriteLine(" ");
double resultado = 0.0;
Console.WriteLine ("ingrese el primer numero: ");
double a = double.Parse(Console.ReadLine());
Console.WriteLine ("ingrese el segundo numero: ");
double b = double.Parse(Console.ReadLine());
Console.WriteLine( "ingrese opcion: ");
int opc = int.Parse(Console.ReadLine());
switch (opc)
{
    case 1:
        resultado = a + b;
        break;
    case 2:
        resultado = a - b;
        break;
    case 3:
        resultado = a * b;  
        break;
    case 4:
        if (b!= 0)
        {
            resultado = a / b;
        }
        else
        {
            Console.Write("No se puede dividir por cero ");
        }
        break;
    default:    
        Console.Write("OPCION NO EXISTE");
        break;

}
Console.WriteLine("Resultado: " + resultado );

