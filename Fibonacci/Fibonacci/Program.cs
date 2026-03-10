long a = 0;
long b = 1;
int c;

Console.WriteLine("**Sequência de Fibonacci**");
Console.Write("Digite o limite de termos da sequência: ");
c = int.Parse(Console.ReadLine());

    for (int i = 0; i < c; i++)
{
    Console.WriteLine(a);
    long proximo = a + b;
    a = b;
    b = proximo;
}