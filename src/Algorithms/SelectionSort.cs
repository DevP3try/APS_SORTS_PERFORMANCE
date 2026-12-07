namespace APS_SORTS_PERFORMANCE.Algorithms
{
    /// <summary>
    /// Selection Sort implementation. Iterative, in-place, unstable.
    /// Time complexity is quadratic in the best, average and worst cases.
    /// </summary>
    public sealed class SelectionSort : ISortingAlgorithm
    {
        public string Name => "Selection Sort";

        public string TimeComplexityBest => "O(n^2)";

        public string TimeComplexityAverage => "O(n^2)";

        public string TimeComplexityWorst => "O(n^2)";

        public string SpaceComplexity => "O(1)";

        public void Sort(int[] array)
        {
            ArgumentNullException.ThrowIfNull(array);
            if (array.Length <= 1)
            {
                return;
            }

            for (int i = 0; i < array.Length - 1; i++)
            {
                int smallest = i;

                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[j] < array[smallest])
                    {
                        smallest = j;
                    }
                }

                if (smallest != i)
                {
                    int temporary = array[i];
                    array[i] = array[smallest];
                    array[smallest] = temporary;
                }
            }
        }
    }
}
