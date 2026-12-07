using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace APS_SORTS_PERFORMANCE.Benchmarking
{
    /// <summary>
    /// Loads benchmark datasets from external text files or synthesizes
    /// deterministic in-memory datasets for stress testing.
    /// </summary>
    public sealed class DatasetLoader
    {
        public static readonly int[] SyntheticSizes = { 100, 1_000, 10_000, 50_000 };

        public static List<(string Name, int[] Data)> CreateSyntheticDatasets()
        {
            var datasets = new List<(string Name, int[] Data)>();

            foreach (int size in SyntheticSizes)
            {
                datasets.Add(("Synthetic_Random_N" + size, GenerateRandom(size)));
                datasets.Add(("Synthetic_Ascending_N" + size, GenerateAscending(size)));
                datasets.Add(("Synthetic_Descending_N" + size, GenerateDescending(size)));
                datasets.Add(("Synthetic_HighDuplicates_N" + size, GenerateHighDuplicates(size)));
            }

            return datasets;
        }

        public static string? FindDadosDirectory()
        {
            string? current = Directory.GetCurrentDirectory();

            while (!string.IsNullOrEmpty(current))
            {
                string candidate = Path.Combine(current, "dados");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                current = Path.GetDirectoryName(current);
            }

            return null;
        }

        public static int[] LoadFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return Array.Empty<int>();
            }

            return File.ReadAllLines(path)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => int.Parse(line.Trim()))
                .ToArray();
        }

        public static List<(string Name, int[] Data)> LoadDirectory(string path)
        {
            var datasets = new List<(string Name, int[] Data)>();

            if (!Directory.Exists(path))
            {
                return datasets;
            }

            foreach (string file in Directory.GetFiles(path, "*.txt"))
            {
                int[] data = LoadFile(file);

                if (data.Length > 0)
                {
                    datasets.Add((Path.GetFileName(file), data));
                }
            }

            return datasets;
        }

        private static int[] GenerateRandom(int size)
        {
            Random random = new(42);
            int[] data = new int[size];

            for (int i = 0; i < size; i++)
            {
                data[i] = random.Next(0, 1_000_000);
            }

            return data;
        }

        private static int[] GenerateAscending(int size)
        {
            return Enumerable.Range(0, size).ToArray();
        }

        private static int[] GenerateDescending(int size)
        {
            return Enumerable.Range(0, size).Select(index => size - 1 - index).ToArray();
        }

        private static int[] GenerateHighDuplicates(int size)
        {
            Random random = new(42);
            int[] data = new int[size];

            for (int i = 0; i < size; i++)
            {
                data[i] = random.Next(0, 100);
            }

            return data;
        }
    }
}
