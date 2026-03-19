    int idade;


        Console.WriteLine("====================");
        Console.WriteLine("       IDADE:       ");
        Console.WriteLine("====================");


        Console.WriteLine("Digite sua idade :");
            idade = int.Parse(Console.ReadLine());

        if (idade < 0)
        {
            Console.WriteLine("Idade inválida");    
        }
        else if (idade <= 12)
        {
            Console.WriteLine("Criança");
        }
        else if (idade <= 17)
        {
            Console.WriteLine("Adolescente");
        }
        else
        {
            Console.WriteLine("Adulto");
        }