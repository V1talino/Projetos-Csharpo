using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Média
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1° Passo - Declarar as Variaveis
            string NomeAluno;
            float nota01, nota02, nota03, media;

            //2° Passo - Entrada de dados
            Console.WriteLine("Seja bem vindo ao Boletim Virtual");

            Console.Write("Digite o nome do Aluno: ");
            NomeAluno = Console.ReadLine();

            Console.Write("Digite sua Primera Nota: ");
            nota01 = float.Parse(Console.ReadLine());

            Console.Write("Digite sua Primera Nota: ");
            nota02 = float.Parse (Console.ReadLine());

            Console.Write("Digite Sua Terceira Nota: ");
            nota03 = float.Parse (Console.ReadLine());


            //3° Passo - Processamento
            media = (nota01 + nota02 + nota03) / 3;

            //4° Passo - Saída de Dados
            Console.WriteLine("Aluno : " + NomeAluno);
            Console.WriteLine("Media : " + media);
            if (media >= 5)
            {
                Console.WriteLine("Você Foi Aprovado!, Parabens voce Ganhou uma xibata");
            }


            else if (media >= 3 && media<= 4 ) 
            {
                Console.WriteLine("Você Infelizmente esta de RECUPERAÇÃO , bosta seca do crlh!!");
            }


            else
            {
                Console.WriteLine("Você Foi Reprovado, agora pega na minha benga !!");
            }

        }
    }
}
