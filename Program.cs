using System;
using System.Threading.Tasks.Dataflow;

class Program
{
    static void Main()
    {
        int numero1, numero2, idade;

     
        Console.WriteLine("CONDIÇÕES COMPLETAS:");  


        Console.WriteLine("====================");
        Console.WriteLine("        SOMA:       ");
        Console.WriteLine("====================");


        Console.WriteLine("Digite o primeiro numero:");
            numero1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite o segundo numero:");
            numero2 = int.Parse(Console.ReadLine()); 

        int soma = numero1 + numero2;

        Console.WriteLine("A soma é: " + soma);   


        Console.WriteLine("====================");
        Console.WriteLine("    MULTIPLICAÇÃO:  ");
        Console.WriteLine("====================");


        Console.WriteLine("Digite o Primeiro numero:");
            numero1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o Segundo numero:");
            numero2 = int.Parse(Console.ReadLine());

        int multiplicaçao = numero1 * numero2;

        Console.WriteLine("A multiplicação é: " + multiplicaçao);


        Console.WriteLine("====================");
        Console.WriteLine("      DIVISÃO:      ");
        Console.WriteLine("====================");


        Console.WriteLine("Digite o Primeiro numero:");
            numero1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o Segundo numero:");
            numero2 = int.Parse(Console.ReadLine());

        if (numero2 != 0)
        {
           double divisao = (double)numero1 / numero2;
            Console.WriteLine("Divisão: " + divisao);
        }
        else
        {
        Console.WriteLine("Não é possivel dividir por zero ");
        }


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


        Console.WriteLine("====================");
        Console.WriteLine("    ORDEM NUMEROS:  ");
        Console.WriteLine("====================");


        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(i);
        }
        for (int i = 10; i >= 1; i--)
        {
            Console.WriteLine(i);
        }


        Console.WriteLine("====================");
        Console.WriteLine("       TABUADA:     ");
        Console.WriteLine("====================");


        Console.WriteLine("Digite um numero: ");
            int numero = int.Parse(Console.ReadLine());

        for (int i = 1;  i <= 10; i++)
        {
           Console.WriteLine(numero + " x " + i + " = " + (numero * i));
        }
    }
}
