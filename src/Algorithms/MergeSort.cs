using System;

namespace APS_SORTS_PERFORMANCE.Algorithms
{
    /// <summary>
    /// Merge Sort implementation. Recursive divide-and-conquer, stable,
    /// linearithmic time in the best, average and worst cases.
    /// </summary>
    public sealed class MergeSort : ISortingAlgorithm
    {
        public string Name => "Merge Sort";

        public string TimeComplexityBest => "O(n log n)";

        public string TimeComplexityAverage => "O(n log n)";

        public string TimeComplexityWorst => "O(n log n)";

        public string SpaceComplexity => "O(n)";

        public void Sort(int[] array)
        {
            ArgumentNullException.ThrowIfNull(array);
            if (array.Length <= 1)
            {
                return;
            }

            int[] auxiliary = new int[array.Length];
            Dividir(array, auxiliary, 0, array.Length - 1);
        }

        private static void Dividir(int[] array, int[] auxiliary, int start, int end)
        {
            if (start >= end)
            {
                return;
            }

            int middle = start + (end - start) / 2;

            Dividir(array, auxiliary, start, middle);
            Dividir(array, auxiliary, middle + 1, end);
            Intercalar(array, auxiliary, start, middle, end);
        }

        private static void Intercalar(int[] array, int[] auxiliary, int start, int middle, int end)
        {
            int left = start;
            int right = middle + 1;
            int position = start;

            while (left <= middle && right <= end)
            {
                if (array[left] <= array[right])
                {
                    auxiliary[position] = array[left];
                    left++;
                }
                else
                {
                    auxiliary[position] = array[right];
                    right++;
                }

                position++;
            }

            while (left <= middle)
            {
                auxiliary[position] = array[left];
                left++;
                position++;
            }

            while (right <= end)
            {
                auxiliary[position] = array[right];
                right++;
                position++;
            }

            for (int i = start; i <= end; i++)
            {
                array[i] = auxiliary[i];
            }
        }
    }
}
