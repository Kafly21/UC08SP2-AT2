Random random = new Random();
int n1 = random.Next(1, 100);
int n2;
int tentativas = 1;

Console.WriteLine("\n-- Jogo da Advinhação --\n");
Console.WriteLine("Eu, o Magnífico Maquínicios Máquino, mestre da advinhação e leitura de dados proponho um desafio a você.");
Console.WriteLine("Em vez de ler a sua mente, você terá que ler a minha! Estou pensando em um número de 1 a 100, consegue advinhar qual é?");

do 
{

    Console.Write("\nO número que estou pensando: ");
    n2 = int.Parse(Console.ReadLine());

    if (n2 == n1)
    {
        Console.WriteLine($"Você acertou o número! Foram necessárias {tentativas} tentativas.");
         // um feedback pra dar uma animada no jogador depois de encerrar
            switch (tentativas)
            {
                case 1:
                    Console.WriteLine("Um palpite de sorte ou um verdadeiro talento para adivinhar? Mágnifico!");
                    break;
                case int n when (n <= 5):
                    Console.WriteLine("Você é um verdadeiro mestre da adivinhação!");
                    break;
                case int n when (n <= 8):
                    Console.WriteLine("Uau, ótimas habilidades para adivinhar! Quem sabe você não vire um mestre no futuro?");
                    break;
                case int n when (n <= 10):
                    Console.WriteLine("Você possui um bom instinto para adivinhção!");
                    break;
                default:
                    Console.WriteLine("Decepcionante. Com mais prática, talvez você possa melhorar suas habilidades de adivinhação.");
                    break;
            }
    }

    if (n2 > n1)
    {
        Console.WriteLine("Está acima do meu número!");
    }

    if (n2 < n1)
    {
        Console.WriteLine("Está abaixo do meu número!");
    }

    if (n2 != n1) // Para evitar contar a última tentativa quando o jogador acertar o número.
    {
        tentativas++;
    }

} while (n2 != n1); // O jogo fica continuando e continuando até o jogador acertar o número. Mas também se passar de 10 tentativas a pessoa já pode desistir, né?



