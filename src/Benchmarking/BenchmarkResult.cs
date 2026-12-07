using System;
using System.Collections.Generic;
using System.Linq;

namespace APS_SORTS_PERFORMANCE.Benchmarking
{
    /// <summary>
    /// Aggregated statistical results of a benchmark run.
    /// </summary>
    public sealed class BenchmarkResult
    {
        public string Algorithm { get; init; } = string.Empty;

        public string Dataset { get; init; } = string.Empty;

        public int? ElementCount { get; init; }

        public bool Correct { get; init; }

        public List<double> TimingsMs { get; } = new();

        public double MeanMs { get; set; }

        public double MedianMs { get; set; }

        public double MinMs { get; set; }

        public double MaxMs { get; set; }

        public double StdDevMs { get; set; }

        public void AddTiming(double milliseconds)
        {
            TimingsMs.Add(milliseconds);
        }

        public void ComputeStatistics()
        {
            if (TimingsMs.Count == 0)
            {
                MeanMs = 0d;
                MedianMs = 0d;
                MinMs = 0d;
                MaxMs = 0d;
                StdDevMs = 0d;
                return;
            }

            List<double> sorted = new(TimingsMs);
            sorted.Sort();

            MeanMs = TimingsMs.Average();
            MedianMs = sorted.Count % 2 == 1
                ? sorted[sorted.Count / 2]
                : (sorted[sorted.Count / 2 - 1] + sorted[sorted.Count / 2]) / 2d;
            MinMs = sorted[0];
            MaxMs = sorted[sorted.Count - 1];

            double mean = MeanMs;
            double variance = TimingsMs.Count > 1
                ? TimingsMs.Average(value => (value - mean) * (value - mean)) / (TimingsMs.Count - 1)
                : 0d;

            StdDevMs = Math.Sqrt(variance);
        }
    }
}
