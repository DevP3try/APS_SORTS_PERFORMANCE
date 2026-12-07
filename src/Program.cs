using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using APS_SORTS_PERFORMANCE.Algorithms;
using APS_SORTS_PERFORMANCE.Benchmarking;

namespace APS_SORTS_PERFORMANCE
{
    internal static class Program
    {
        private const string DefaultDatasetFileName = "dtdecr50kdup2.txt";
        private const int DefaultRepetitionCount = 10;

        private static readonly ISortingAlgorithm[] Algorithms = new ISortingAlgorithm[]
        {
            new SelectionSort(),
            new MergeSort(),
            new BucketSort()
        };

        private static int Main(string[] args)
        {
            string? datasetPath = null;
            string? directoryPath = null;
            bool useSynthetic = false;
            int repetitions = DefaultRepetitionCount;
            string? exportPath = null;

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--file":
                        if (i + 1 >= args.Length)
                        {
                            PrintUsage();
                            return 2;
                        }

                        datasetPath = args[++i];
                        break;

                    case "--dir":
                        if (i + 1 >= args.Length)
                        {
                            PrintUsage();
                            return 2;
                        }

                        directoryPath = args[++i];
                        break;

                    case "--synthetic":
                        useSynthetic = true;
                        break;

                    case "--runs":
                        if (i + 1 >= args.Length || !int.TryParse(args[++i], out repetitions) || repetitions < 1)
                        {
                            Console.Error.WriteLine("Invalid value for --runs. It must be a positive integer.");
                            PrintUsage();
                            return 2;
                        }

                        break;

                    case "--export":
                        if (i + 1 >= args.Length)
                        {
                            PrintUsage();
                            return 2;
                        }

                        exportPath = args[++i];
                        break;

                    case "--help":
                    case "-h":
                        PrintUsage();
                        return 0;

                    default:
                        Console.Error.WriteLine($"Unknown argument: {args[i]}");
                        PrintUsage();
                        return 2;
                }
            }

            List<(string Name, int[] Data)> datasets = CreateDatasets(datasetPath, directoryPath, useSynthetic);
            var results = new List<BenchmarkResult>();

            foreach (var dataset in datasets)
            {
                string datasetName = dataset.Name;
                int[] data = dataset.Data;

                if (data.Length == 0)
                {
                    continue;
                }

                foreach (ISortingAlgorithm algorithm in Algorithms)
                {
                    BenchmarkResult result = new BenchmarkRunner().Run(algorithm, data, datasetName, repetitions);
                    results.Add(result);
                }
            }

            foreach (BenchmarkResult result in results)
            {
                Console.WriteLine(string.Format(
                    "{0,-18} | {1,-28} | {2,8} | {3,12} | {4,12} | {5,12} | {6,12} | {7,12} | {8}",
                    result.Algorithm,
                    result.Dataset,
                    result.ElementCount?.ToString() ?? "0",
                    result.MeanMs.ToString("F6", CultureInfo.InvariantCulture),
                    result.MedianMs.ToString("F6", CultureInfo.InvariantCulture),
                    result.MinMs.ToString("F6", CultureInfo.InvariantCulture),
                    result.MaxMs.ToString("F6", CultureInfo.InvariantCulture),
                    result.StdDevMs.ToString("F6", CultureInfo.InvariantCulture),
                    result.Correct));
            }

            if (exportPath is not null)
            {
                new CsvExporter().Export(exportPath, results);
            }

            return 0;
        }

        private static List<(string Name, int[] Data)> CreateDatasets(string? datasetPath, string? directoryPath, bool useSynthetic)
        {
            if (useSynthetic)
            {
                return DatasetLoader.CreateSyntheticDatasets();
            }

            if (datasetPath is not null)
            {
                int[] data = DatasetLoader.LoadFile(datasetPath);
                return new List<(string Name, int[] Data)> { (Path.GetFileName(datasetPath), data) };
            }

            if (directoryPath is not null)
            {
                return DatasetLoader.LoadDirectory(directoryPath);
            }

            string? dadosDirectory = DatasetLoader.FindDadosDirectory();
            string defaultPath = Path.Combine(dadosDirectory ?? "dados", DefaultDatasetFileName);

            if (File.Exists(defaultPath))
            {
                int[] data = DatasetLoader.LoadFile(defaultPath);
                return new List<(string Name, int[] Data)> { (Path.GetFileName(defaultPath), data) };
            }

            return DatasetLoader.CreateSyntheticDatasets();
        }

        private static void PrintUsage()
        {
            Console.WriteLine("APS_SORTS_PERFORMANCE - Empirical sorting benchmark engine.");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  dotnet run --project src -- [--file <path>] [--dir <path>] [--synthetic] [--runs <number>] [--export <path>] [--help]");
            Console.WriteLine();
            Console.WriteLine("Options:");
            Console.WriteLine("  --file <path>    Benchmark a specific dataset file.");
            Console.WriteLine("  --dir <path>     Benchmark all .txt files in a directory.");
            Console.WriteLine("  --synthetic      Run the synthetic multi-size benchmark sweep.");
            Console.WriteLine("  --runs <number>  Number of measured repetitions per dataset (default: 10).");
            Console.WriteLine("  --export <path>  Export aggregated results to a CSV file.");
            Console.WriteLine("  --help           Print this usage information.");
        }
    }
}
