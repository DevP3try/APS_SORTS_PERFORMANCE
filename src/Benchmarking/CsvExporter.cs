using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace APS_SORTS_PERFORMANCE.Benchmarking
{
    /// <summary>
    /// Exports benchmark results to a delimited CSV file.
    /// </summary>
    public sealed class CsvExporter
    {
        public void Export(string path, IEnumerable<BenchmarkResult> results)
        {
            var lines = new List<string>
            {
                "Algorithm;Dataset;N;MeanMs;MedianMs;MinMs;MaxMs;StdDevMs;Correct"
            };

            foreach (BenchmarkResult result in results)
            {
                lines.Add(string.Join(";", new object[]
                {
                    result.Algorithm,
                    result.Dataset,
                    result.ElementCount?.ToString() ?? string.Empty,
                    result.MeanMs.ToString("F6", CultureInfo.InvariantCulture),
                    result.MedianMs.ToString("F6", CultureInfo.InvariantCulture),
                    result.MinMs.ToString("F6", CultureInfo.InvariantCulture),
                    result.MaxMs.ToString("F6", CultureInfo.InvariantCulture),
                    result.StdDevMs.ToString("F6", CultureInfo.InvariantCulture),
                    result.Correct ? "true" : "false"
                }));
            }

            File.WriteAllLines(path, lines);
        }
    }
}
