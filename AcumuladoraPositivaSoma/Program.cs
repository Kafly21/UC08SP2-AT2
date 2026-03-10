int resultado = 0, num;

Console.WriteLine("-- Calculadora de Soma Acumulada Positiva --");
Console.WriteLine("Digite números para somar. Digite um número negativo para encerrar.");
do
{
    Console.Write("Digite um número: ");
    num = int.Parse(Console.ReadLine());

    if (num >= 0)
    {
        resultado += num;
        Console.WriteLine($"Soma acumulada: {resultado}\n");
    }
    else
    {
        Console.WriteLine("Número negativo detectado. Encerrando a calculadora.");
    }

} while (num >= 0);