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
            
            // Resultado de referência, preparado fora da medição.
        int[] esperado = (int[])vetorOriginal.Clone();
        Array.Sort(esperado);

        // Aquecimento: execução não incluída nos resultados.
        int[] aquecimento = (int[])vetorOriginal.Clone();
        SelectionSort.Ordenar(aquecimento);

        string pastaResultados = "resultados";
        Directory.CreateDirectory(pastaResultados);

        string nomeArquivo = Path.GetFileNameWithoutExtension(caminhoArquivo);
        string identificador = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");

        string caminhoCsv = Path.Combine(
            pastaResultados,
            $"selection_{nomeArquivo}_{identificador}.csv"
        );

        using (var escritor = new StreamWriter(caminhoCsv))
        {
            escritor.WriteLine(
                "Algoritmo;Arquivo;Quantidade;Execucao;Tempo_ms;Correto"
            );

            for (int execucao = 1; execucao <= 10; execucao++)
            {
                // Cada repetição recebe os mesmos dados originais.
                int[] vetorSelection = (int[])vetorOriginal.Clone();

                var cronometro = new Stopwatch();

                cronometro.Start();
                SelectionSort.Ordenar(vetorSelection);
                cronometro.Stop();

                // Conferência e gravação ficam fora do cronômetro.
                bool correto = vetorSelection.SequenceEqual(esperado);
                double tempoMs = cronometro.Elapsed.TotalMilliseconds;

                string tempoTexto = tempoMs.ToString(
                    "F6",
                    System.Globalization.CultureInfo.GetCultureInfo("pt-BR")
                );

                escritor.WriteLine(
                    $"Selection Sort;{Path.GetFileName(caminhoArquivo)};" +
                    $"{vetorOriginal.Length};{execucao};{tempoTexto};{correto}"
                );

                Console.WriteLine(
                    $"Execução {execucao}: {tempoTexto} ms | Correto: {correto}"
                );

                if (!correto)
                    throw new InvalidOperationException("A ordenação falhou.");
            }
        }

        Console.WriteLine($"Resultados salvos em: {Path.GetFullPath(caminhoCsv)}");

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

