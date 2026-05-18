using System;
using System.ComponentModel.DataAnnotations;

namespace Logica1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Extremos (achar maior e menor)");
            Console.WriteLine("2. Acumulador (soma e média)");
            Console.WriteLine("3. Busca com Break (a flag booleana)");
            Console.WriteLine("4. Reverso (andando de trás para frente)");
            Console.Write("Escolha uma Opção: ");
            int menu = int.Parse(Console.ReadLine());

            switch (menu) 
            {
                case 1:
                    Console.WriteLine("Extremos (achar maior e menor)");
                    extremos();
                    break;
                case 2:
                    Console.WriteLine("Acumulador (soma e média)");
                    break;
                case 3:
                    Console.WriteLine("Busca com Break (a flag booleana)");
                    break; 
                case 4:
                    Console.WriteLine("Reverso (andando de trás para frente)");
                    break;
            }

            static void extremos()
            {
                int[] valores = { 45, 12, 89, 3, 50 };
                int maiorValor = valores[0];
                int menorValor = valores[0];

                for (int i = 0; i < valores.Length; i++)
                {
                    if (valores[i] > maiorValor)
                    {
                        maiorValor = valores[i];
                    }
                    if (valores[i] < menorValor)
                    {
                        menorValor = valores[i];
                    }
                    
                }
                Console.WriteLine();
                Console.WriteLine($"Maior {maiorValor} | Menor {menorValor}");
            }

        }
    }
}