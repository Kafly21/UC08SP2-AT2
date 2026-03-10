using System.Reflection.Metadata.Ecma335;
using System.Runtime.Serialization.Formatters;

int opcao, num, voto;
string nome;


List<string> nomes = new List<string>();
List<int> numeros = new List<int>();
List<int> votos = new List<int>();

do //Fazer o menu se repetir enquanto...
{
        Console.WriteLine("*** Urna Eletrônica ***");
        Console.WriteLine("1 - Cadastrar candidato");
        Console.WriteLine("2 - Votar");
        Console.WriteLine("3 - Encerrar votação e ver resultado");
        Console.Write("Digite número da opção desejada: ");
        opcao = int.Parse(Console.ReadLine());

        Console.WriteLine(""); // Para pular linha e ficar mais bonito

        switch (opcao)
        {
            case 1:
                Console.Write("Insira nome do candidato: ");
                nome = Console.ReadLine();
                Console.Write("Insira número do candidato: ");
                num = int.Parse(Console.ReadLine());

            if (numeros.Contains(num))
            {
                Console.Write("Número já está cadastrado");
                Console.WriteLine();
            }
            else
            {
                nomes.Add(nome);
                numeros.Add(num);
                votos.Add(0);
                Console.WriteLine("Candidato cadastrado com sucesso");
                Console.WriteLine("");
            } break;

            case 2:

                if (numeros.Count == 0)
                {
                    Console.WriteLine("Nenhum candidato cadastrado ainda");
                }

                Console.WriteLine("** Candidatos **");
                for (int i = 0; i < numeros.Count; i++)
                {
                    Console.WriteLine($"{nomes[i]} - {numeros[i]}"); // Pra exibir a lista dos candidatos com número
                }
                Console.Write("Insira o número do candidato para votar: ");
                voto = int.Parse(Console.ReadLine());

               

            for (int i = 0; i < numeros.Count; i++)
            {
                if (numeros[i] == voto)
                {
                    votos[i]++;
                    Console.WriteLine($"Votos contabilizados para {nomes[i]}");
                    Console.WriteLine();
                }
            }
            break;
        }
} while (opcao != 3); //Repetir enquanto opcao diferente de 3, ou seja: se a pessoa escolher a opcao 3 que encerra a votação, a repetição vai acabar

Console.WriteLine("** Resultado Final **");
for (int i = 0; i < numeros.Count; i++)
{
    Console.WriteLine($"{nomes[i]} ({numeros[i]}) - {votos[i]} voto(s)");
}