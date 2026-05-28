using System;

class AppAreaCircunferencia
{
    static void Main()
    {
        double raio;
        double area;

        Console.Write("Digite o valor do raio: ");
        raio = Convert.ToDouble(Console.ReadLine());

        area = Math.PI * Math.Pow(raio, 2);

        Console.WriteLine("Área da circunferência: " + area);

        Console.ReadKey();
    }
}
