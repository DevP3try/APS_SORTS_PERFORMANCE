
using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using APS_SORTS_PERFORMANCE;

class Program
{
    static void Main(string[] args)
    {
       
        string caminho = Path.Combine(
            Directory.GetCurrentDirectory(),
            "dados",
            "numeros.txt"
        );

        if (!File.Exists(caminho))
        {
            Console.WriteLine("Arquivo não encontrado!");
            return;
        }

      
        int[] vetor = File.ReadAllLines(caminho)
            .Where(linha => !string.IsNullOrWhiteSpace(linha))
            .Select(linha => int.Parse(linha))
            .ToArray();

        Console.WriteLine("Vetor original:");
        Console.WriteLine(string.Join(", ", vetor));

        Stopwatch cronometro = Stopwatch.StartNew();

        MergeSort.Ordenar(vetor);

        cronometro.Stop();

        Console.WriteLine("\nVetor ordenado:");
        Console.WriteLine(string.Join(", ", vetor));

        
        bool ordenado = true;

        for (int i = 0; i < vetor.Length - 1; i++)
        {
            if (vetor[i] > vetor[i + 1])
            {
                ordenado = false;
                break;
            }
        }

        Console.WriteLine("\nOrdenação correta: " +
            (ordenado ? "SIM" : "NÃO"));

        Console.WriteLine(
            $"Tempo de execução: {cronometro.Elapsed.TotalMilliseconds:F4} ms"
        );
    }
}
