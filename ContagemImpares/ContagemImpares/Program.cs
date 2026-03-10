int num, impar = 0, par = 0;

do
{
    Console.WriteLine("\nContagem de Números Pares e Ímpares");
    Console.WriteLine("Aviso: O número [0] encerra o programa");
    Console.Write("Insira um número: ");
    num = int.Parse(Console.ReadLine());

    for (int i = 0; i <= num; i++)
    {
        if (i % 2 == 0)
        {
            par++;
        }
    }
    for (int i = 0; i <= num; i++)
    {
        if (i % 2 != 0)
        {
            impar++;
        }
    }
    Console.WriteLine($"Entre 0 e {num} existem {par} números pares e {impar} números ímpares");
    par = 0;
    impar = 0;
} while (num > 0);

if (num == 0)
{
    Console.WriteLine("Programa encerrado! Obrigado por testar!");
}
