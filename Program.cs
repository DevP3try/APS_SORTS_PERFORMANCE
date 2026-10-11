using System;
using System.Diagnostics;
using System.IO;

namespace APS_SORTS_PERFORMANCE
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Caminho de um dos arquivos .txt da coleção de dados externos
            string caminhoArquivo = "dados/dados_exemplo.txt";

            if (!File.Exists(caminhoArquivo))
            {
                Console.WriteLine($"Erro: O arquivo {caminhoArquivo} não foi encontrado.");
                return;
            }

            // 2. AQUISIÇÃO DOS DADOS (FORA DO CRONÔMETRO - Exigência do edital da APS)[cite: 10]
            string[] linhas = File.ReadAllLines(caminhoArquivo);
            int[] vetorOriginal = Array.ConvertAll(linhas, int.Parse);

            Console.WriteLine($"[Leitura Concluída] Arquivo carregado com {vetorOriginal.Length} elementos.");
            Stopwatch stopwatch = new Stopwatch();

            
            /*
            // ---------------------------------------------------------
            // TESTE 1: SELECTION SORT (Responsabilidade da Dupla 1)
            // ---------------------------------------------------------
            int[] vetorSelection = (int[])vetorOriginal.Clone(); // Clona para preservar a massa original
            
            stopwatch.Start(); // INICIA O CRONÔMETRO APENAS PARA O SORT
            SelectionSort.Ordenar(vetorSelection);
            stopwatch.Stop(); // PARA O CRONÔMETRO
            
            Console.WriteLine($"Selection Sort - Tempo: {stopwatch.ElapsedMilliseconds} ms");
            stopwatch.Reset();
            */

            /*
            // ---------------------------------------------------------
            // TESTE 2: MERGE SORT (Responsabilidade da Dupla 2)
            // ---------------------------------------------------------
            int[] vetorMerge = (int[])vetorOriginal.Clone();
            
            stopwatch.Start();
            MergeSort.Ordenar(vetorMerge, 0, vetorMerge.Length - 1);
            stopwatch.Stop();
            
            Console.WriteLine($"Merge Sort - Tempo: {stopwatch.ElapsedMilliseconds} ms");
            stopwatch.Reset();
            */

            /*
            // ---------------------------------------------------------
            // TESTE 3: BUCKET SORT (Responsabilidade da Dupla 3)
            // ---------------------------------------------------------
            int[] vetorBucket = (int[])vetorOriginal.Clone();
            
            stopwatch.Start();
            BucketSort.Ordenar(vetorBucket);
            stopwatch.Stop();
            
            Console.WriteLine($"Bucket Sort - Tempo: {stopwatch.ElapsedMilliseconds} ms");

            Console.WriteLine("\nPressione qualquer tecla para encerrar.");
            Console.ReadKey();
            */
        }
    }
}