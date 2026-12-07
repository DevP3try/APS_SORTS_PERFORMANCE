using System;

namespace APS_SORTS_PERFORMANCE.Algorithms
{
    /// <summary>
    /// Bucket Sort implementation. Distributes elements into n buckets and
    /// sorts each bucket with Insertion Sort. Average time complexity is linear.
    /// </summary>
    public sealed class BucketSort : ISortingAlgorithm
    {
        public string Name => "Bucket Sort";

        public string TimeComplexityBest => "O(n)";

        public string TimeComplexityAverage => "O(n)";

        public string TimeComplexityWorst => "O(n^2)";

        public string SpaceComplexity => "O(n)";

        public void Sort(int[] array)
        {
            ArgumentNullException.ThrowIfNull(array);
            if (array.Length < 2)
            {
                return;
            }

            int n = array.Length;
            int min = array[0];
            int max = array[0];

            for (int i = 1; i < n; i++)
            {
                if (array[i] < min)
                {
                    min = array[i];
                }

                if (array[i] > max)
                {
                    max = array[i];
                }
            }

            if (min == max)
            {
                return;
            }

            int bucketCount = n;
            long range = (long)max - min + 1;
            int[] starts = new int[bucketCount + 1];

            for (int i = 0; i < n; i++)
            {
                int bucket = GetBucketIndex(array[i], min, range, bucketCount);
                starts[bucket + 1]++;
            }

            for (int b = 0; b < bucketCount; b++)
            {
                starts[b + 1] += starts[b];
            }

            int[] auxiliary = new int[n];
            int[] positions = new int[bucketCount];

            for (int i = 0; i < n; i++)
            {
                int bucket = GetBucketIndex(array[i], min, range, bucketCount);
                auxiliary[starts[bucket] + positions[bucket]] = array[i];
                positions[bucket]++;
            }

            for (int b = 0; b < bucketCount; b++)
            {
                SortBucket(auxiliary, starts[b], starts[b + 1] - 1);
            }

            Array.Copy(auxiliary, array, n);
        }

        private static int GetBucketIndex(int value, int min, long range, int bucketCount)
        {
            return (int)(((long)value - min) * bucketCount / range);
        }

        private static void SortBucket(int[] values, int left, int right)
        {
            for (int i = left + 1; i <= right; i++)
            {
                int key = values[i];
                int j = i - 1;

                while (j >= left && values[j] > key)
                {
                    values[j + 1] = values[j];
                    j--;
                }

                values[j + 1] = key;
            }
        }
    }
}
