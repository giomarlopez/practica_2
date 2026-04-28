Console.WriteLine( "Ingrese nota: " );
double nota =double.Parse(Console.ReadLine());
if (nota <=20 && nota >=0 )
{
    if (nota >=20)
    {
        Console.WriteLine("Exelente");
    }
    else if (nota >=11)
    {
        Console.WriteLine("Aprobado");
    }
    else
    {
        Console.WriteLine(" Desaprobado ");
    }
}
else
{
    Console.WriteLine("Nota no valida");
}