using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using APS_SORTS_PERFORMANCE.Algorithms;

namespace APS_SORTS_PERFORMANCE.Benchmarking
{
    /// <summary>
    /// Executes the sorting benchmark protocol: one unmeasured warm-up pass
    /// followed by a configurable number of measured repetitions with
    /// correctness verification against a reference sorted array.
    /// </summary>
    public sealed class BenchmarkRunner
    {
        public BenchmarkResult Run(
            ISortingAlgorithm algorithm,
            int[] dataset,
            string datasetName,
            int repetitions)
        {
            ArgumentNullException.ThrowIfNull(algorithm);
            ArgumentNullException.ThrowIfNull(dataset);
            if (repetitions < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(repetitions),
                    "Repetitions must be greater than or equal to one.");
            }

            int[] warmUp = (int[])dataset.Clone();
            algorithm.Sort(warmUp);

            var timings = new List<double>();
            bool allCorrect = true;

            for (int i = 0; i < repetitions; i++)
            {
                int[] array = (int[])dataset.Clone();
                Stopwatch stopwatch = Stopwatch.StartNew();
                algorithm.Sort(array);
                stopwatch.Stop();

                bool isSorted = IsSorted(array);
                bool isCorrect = isSorted && ContainsSameElements(array, dataset);

                if (!isCorrect)
                {
                    allCorrect = false;
                }

                timings.Add(stopwatch.Elapsed.TotalMilliseconds);
            }

            BenchmarkResult result = new BenchmarkResult
            {
                Algorithm = algorithm.Name,
                Dataset = datasetName,
                ElementCount = dataset.Length,
                Correct = allCorrect
            };

            foreach (double timing in timings)
            {
                result.AddTiming(timing);
            }

            result.ComputeStatistics();
            return result;
        }

        private static bool IsSorted(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i - 1] > array[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static bool ContainsSameElements(int[] sorted, int[] original)
        {
            int[] reference = (int[])original.Clone();
            Array.Sort(reference);
            return sorted.SequenceEqual(reference);
        }
    }
}
