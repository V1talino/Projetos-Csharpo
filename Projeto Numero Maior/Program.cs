using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Numero_Maior
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1° Passo -  Variaveis
            float num1, num2, num3;

            //2 passo - Declarar As Variaveis
            Console.WriteLine("seja Bem vindo ");

            Console.Write("Digite Seu Primeiro Numero: ");
            num1 = float.Parse(Console.ReadLine());

            Console.Write("Digite Seu Segundo Numero: ");
            num2 = float.Parse(Console.ReadLine());

            Console.Write("Digite Seu Terceiro Numero: ");
            num3 = float.Parse(Console.ReadLine());

            //3° Passo 

            if (num1 > num2 && num1 > num3)
            {
                Console.WriteLine("Seu Maior Número É : " + num1);
            }

            else if (num2 > num1 && num2 > num3)
            {
                Console.WriteLine("Seu Maior Número É : " + num2);
            }
            else
            {
                Console.WriteLine("Seu Maior Número É : " + num3);
            }

        }
    }
}
