using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace APS_SORTS_PERFORMANCE
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Caminho do arquivo .txt com a massa de dados 
            string caminhoArquivo = "dados/dtdecr50kdup2.txt";

            if (!File.Exists(caminhoArquivo))
            {
                Console.WriteLine($"Erro: O arquivo {caminhoArquivo} não foi encontrado.");
                return;
            }

            // 2. LEITURA DOS DADOS (FORA DO CRONÔMETRO
            // Filtra linhas vazias ou com espaços em branco para evitar erros de conversão
            int[] vetorOriginal = File.ReadAllLines(caminhoArquivo)
                .Where(linha => !string.IsNullOrWhiteSpace(linha))
                .Select(linha => int.Parse(linha.Trim()))
                .ToArray();

            Console.WriteLine($"[Leitura Concluída] Arquivo carregado com {vetorOriginal.Length} elementos.");
            Stopwatch stopwatch = new Stopwatch();

            /*
            // ---------------------------------------------------------
            // TESTE 1: SELECTION SORT
            // ---------------------------------------------------------
            int[] vetorSelection = (int[])vetorOriginal.Clone(); // Clona para preservar o vetor original
            
            stopwatch.Start(); // INICIA O CRONÔMETRO APENAS PARA O SORT
            SelectionSort.Ordenar(vetorSelection);
            stopwatch.Stop(); // PARA O CRONÔMETRO
            
            double tempoSelectionMs = (stopwatch.ElapsedTicks * 1000.0) / Stopwatch.Frequency;
            Console.WriteLine($"Selection Sort - Tempo: {tempoSelectionMs:F4} ms");
            stopwatch.Reset();
            */

            /*
            // ---------------------------------------------------------
            // TESTE 2: MERGE SORT
            // ---------------------------------------------------------
            int[] vetorMerge = (int[])vetorOriginal.Clone();
            
            stopwatch.Start();
            MergeSort.Ordenar(vetorMerge);
            stopwatch.Stop();
            
            double tempoMergeMs = (stopwatch.ElapsedTicks * 1000.0) / Stopwatch.Frequency;
            Console.WriteLine($"Merge Sort - Tempo: {tempoMergeMs:F4} ms");
            stopwatch.Reset();
            */

            /*
            // ---------------------------------------------------------
            // TESTE 3: BUCKET SORT
            // ---------------------------------------------------------
            int[] vetorBucket = (int[])vetorOriginal.Clone();
            
            stopwatch.Start();
            BucketSort.Ordenar(vetorBucket);
            stopwatch.Stop();
            
            double tempoBucketMs = (stopwatch.ElapsedTicks * 1000.0) / Stopwatch.Frequency;
            Console.WriteLine($"Bucket Sort - Tempo: {tempoBucketMs:F4} ms");
            stopwatch.Reset();
            */

            /**/
            // ---------------------------------------------------------
            // EXEMPLO: INSERTION SORT 
            // ---------------------------------------------------------
            int[] vetorInsertion = (int[])vetorOriginal.Clone();
            
            stopwatch.Start();
            InsertionSort.Ordenar(vetorInsertion);
            stopwatch.Stop();
            
            double tempoInsertionMs = (stopwatch.ElapsedTicks * 1000.0) / Stopwatch.Frequency;
            Console.WriteLine($"Insertion Sort - Tempo: {tempoInsertionMs:F4} ms");
            stopwatch.Reset();
            /**/

            Console.WriteLine("\nPressione qualquer tecla para encerrar.");
            Console.ReadKey();
        }
    }
}


<<<<<<< HEAD

//teste de performance

//teste 1




//teste da aula  de novo pelo amor de deus 
=======
// teste de Anderson
//teste de performance
>>>>>>> 9d63fbb3d0e0f322dbfb16ff4f73768f5e1b753b
