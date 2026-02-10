using ativi;

Triangulo triangulo= new Triangulo();
Console.WriteLine("digite as medidas dos lados do seu triangulo");
triangulo.x=int.Parse(Console.ReadLine());
triangulo.y=int.Parse(Console.ReadLine());
triangulo.z=int.Parse(Console.ReadLine());

Triangulo triangulo2= new Triangulo();
Console.WriteLine("digite as medidas dos lados do seu triangulo");
triangulo2.x=int.Parse(Console.ReadLine());
triangulo2.y=int.Parse(Console.ReadLine());
triangulo2.z=int.Parse(Console.ReadLine());
Console.WriteLine("a area do primeiro triangulo e "+triangulo.area());
Console.WriteLine("area do segundo triangulo e "+triangulo2.area());
if (triangulo.area() > triangulo2.area())
{
    Console.WriteLine("a area do primeiro triamgulo e maior");
}

else
{
    Console.WriteLine("a area do segundo triangulo e maior");
}