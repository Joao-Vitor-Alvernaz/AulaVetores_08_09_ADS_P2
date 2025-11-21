using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aulaVetores_08_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] vetorB = GerarVetorManual_Random(20, -10, 10);
            ImprimirVetor(vetorB);
        }

        public static int[] GerarVetorManual_Random(int tamanho, int inicio, int fim)
        {
            int[] vetor = new int[tamanho];
            Random random = new Random();
            for (int i = 0; i < tamanho; i++)
            {
                vetor[i] = random.Next(inicio, fim);
            }

            return vetor;
        }
        public static int[] GerarVetorManual_Int(int tamanho)
        {
            int[] vetor = new int[tamanho];
            Console.WriteLine("Preenchendo o Vetor");
            for (int i = 0; i < tamanho; i++)
            {
                Console.Write($"Informe o valor {i + 1} valor: ");
                vetor[i] = Convert.ToInt32(Console.ReadLine());
            }

            return vetor;
        }
        public static double[] GerarVetorManual_Double(int tamanho)
        {
            double[] vetor = new double[tamanho];
            Console.WriteLine("Preenchendo o Vetor");
            for(int i = 0; i < tamanho; i++)
            {
                Console.Write($"Informe o valor {i+1} valor: ");
                vetor[i]= Convert.ToDouble(Console.ReadLine());
            }

            return vetor;
        }

        public static void ImprimirVetor(int[] vetor)
        {
            Console.WriteLine("Imprimindo vetor...");
            int i = 0;
            foreach(int item in vetor)
            {
                i++;
                Console.WriteLine($"O {i}º item é {item}");

            }
        }

        public static void Exercicio1()
        {
            int[] vetor = GerarVetorManual_Int(10);

            for(int i = 10; i >=0; i--)
            {
                Console.WriteLine($"Posição {i}: {vetor[i]}");
            }
        }

        public static void Exercicio2()
        {
            int tamanho = 20;
            int[] vetorA = GerarVetorManual_Random(tamanho, 0,100);
            int[] vetorB = GerarVetorManual_Random(tamanho, 0,100);
            int[] vetorDif = new int[tamanho];

            Console.WriteLine("\nGerando Vetor da Diferença...");
            for(int i = 0; i< tamanho; i++)
            {
                vetorDif[i] = vetorA[i] - vetorB[i];
                Console.WriteLine($"Posição {i}: {vetorA[i]} - {vetorB[i]} = {vetorDif[i]}");
            }
        }

        public static void Exercicio3()
        {
            int tamanho = 20;
            int[] vetor = GerarVetorManual_Random(tamanho, 1, 25);
            Console.Write("Informe um número para procurar no vetor gerado: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            for(int i = 0; i<tamanho; i++)
            {
                if(numero== vetor[i])
                {
                    Console.WriteLine($"O número está na posição {i}");
                }
            }
        }

        public static void Exercicio4()
        {
            int tamanho = 5;
            int[] vetorA = GerarVetorManual_Int(tamanho);
            int[] vetorB = GerarVetorManual_Int(tamanho);
            int[] vetorC = new int[tamanho*2];
            int x = 0;
            for(int i = 0; i < tamanho * 2; i++)
            {
                vetorC[x]= vetorA[i];
                x++;
                vetorC[x]=vetorB[i];
                x++;
            }
        }
    }
}
