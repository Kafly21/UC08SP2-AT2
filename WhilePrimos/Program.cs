        int num, divisores = 0;
        
        Console.Write("Digite um número: ");
        num = int.Parse(Console.ReadLine());

        for (int i = 1; i <= num; i++)
        {
            if (num % i == 0)
            {
                divisores++;
            }
        }

        if (divisores == 2)
        {
            Console.WriteLine("O número é primo.");
        }
        else
        {
            Console.WriteLine("O número não é primo.");
        }
