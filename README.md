<div align="center">

<img src="assets/banner.svg" width="100%" alt="Project Banner" />

[![C#](https://img.shields.io/badge/C%23-181512?style=for-the-badge&labelColor=D4B974&color=D4B974)](https://github.com/DevP3try/APS_SORTS_PERFORMANCE)
[![.NET 11](https://img.shields.io/badge/.NET_11-181512?style=for-the-badge&labelColor=D67A4B&color=D67A4B)](https://github.com/DevP3try/APS_SORTS_PERFORMANCE)
[![Zero Dependencies](https://img.shields.io/badge/Zero_Dependencies-181512?style=for-the-badge&labelColor=6BB37B&color=6BB37B)](https://github.com/DevP3try/APS_SORTS_PERFORMANCE)
[![MIT License](https://img.shields.io/badge/MIT_License-181512?style=for-the-badge&labelColor=D4B974&color=D4B974)](https://github.com/DevP3try/APS_SORTS_PERFORMANCE)

</div>

# APS_SORTS_PERFORMANCE

### Empirical Runtime & Complexity Analysis of Sorting Algorithms in C#

## Overview

`APS_SORTS_PERFORMANCE` is an open-source C# benchmark engine that empirically evaluates classic sorting algorithms against large external datasets of integers.

The engine loads integer arrays from `.txt` dataset files (one value per line), runs each sorting algorithm under a controlled benchmark protocol, verifies correctness, and aggregates statistical metrics (mean, median, minimum, maximum, and standard deviation) from high-resolution `Stopwatch` timing.

## Evaluated Algorithms & Complexity Matrix

| Algorithm | Paradigm | Best | Average | Worst | Auxiliary Space | Stability | Implementation Notes |
|---|---|---|---|---|---|---|---|
| Selection Sort | Iterative in-place | O(n²) | O(n²) | O(n²) | O(1) | No | Single-pass selection of the minimum; no early exit. |
| Merge Sort | Recursive divide and conquer | O(n log n) | O(n log n) | O(n log n) | O(n) | Yes | Reuses a single auxiliary buffer across splits. |
| Bucket Sort | Distribution into buckets + insertion sort | O(n) | O(n) | O(n²) | O(n) | Yes | Linear-time average case with `n` buckets; 64-bit safe bucket indexing. |

## Benchmarking Methodology

- **JIT warm-up:** a single unmeasured warm-up pass is executed before measured repetitions to stabilize JIT compilation.
- **Isolation:** every repetition operates on a fresh clone of the original dataset.
- **Correctness:** after each sort, the result is validated against a reference sorted array (`Array.Sort`) using sequence equality; an `InvalidOperationException` is thrown on failure.
- **Timing:** high-resolution `System.Diagnostics.Stopwatch` measuring `Elapsed.TotalMilliseconds`.
- **Aggregation:** mean, median, minimum, maximum, and standard deviation are computed in C# for each algorithm and dataset.

## Project Structure

```text
APS_SORTS_PERFORMANCE/
├── assets/
│   └── banner.svg
├── dados/                        # Existing dataset files
├── src/
│   ├── APS_SORTS_PERFORMANCE.csproj
│   ├── Program.cs
│   ├── Algorithms/
│   │   ├── ISortingAlgorithm.cs
│   │   ├── SelectionSort.cs
│   │   ├── MergeSort.cs
│   │   └── BucketSort.cs
│   └── Benchmarking/
│       ├── BenchmarkRunner.cs
│       ├── BenchmarkResult.cs
│       ├── DatasetLoader.cs
│       └── CsvExporter.cs
├── .gitignore
├── LICENSE
└── README.md
```

## Getting Started & CLI Usage

```bash
dotnet build src/APS_SORTS_PERFORMANCE.csproj
dotnet run --project src -- --synthetic --runs 3
```

### CLI Flags

| Flag | Description |
|---|---|
| `--file <path>` | Benchmark a specific dataset file. |
| `--dir <path>` | Benchmark all `.txt` files in a directory. |
| `--synthetic` | Run the synthetic multi-size benchmark sweep. |
| `--runs <number>` | Number of measured repetitions per dataset (default: `10`). |
| `--export <path>` | Export aggregated results to a CSV file. |
| `--help` | Print usage instructions and available options. |

## Contributors

Developed as a collaborative Computer Science project at UNIP, with responsibilities divided across sorting implementations and core benchmarking infrastructure:

| Module / Responsibility | Contributors |
| :--- | :--- |
| **Core Architecture, Benchmark Engine & CLI** | [@DevP3try](https://github.com/DevP3try) |
| **Selection Sort** (`SelectionSort.cs`) | [@GabrielPimentel1](https://github.com/GabrielPimentel1) • [@vinicr00](https://github.com/vinicr00) |
| **Merge Sort** (`MergeSort.cs`) | [@Tavoott](https://github.com/Tavoott) • [@Martinstein7](https://github.com/Martinstein7) |
| **Bucket Sort** (`BucketSort.cs`) | [@gustavo-tsp](https://github.com/gustavo-tsp) • [@roro555g](https://github.com/roro555g) |

## License

This project is released under the [MIT License](LICENSE).
