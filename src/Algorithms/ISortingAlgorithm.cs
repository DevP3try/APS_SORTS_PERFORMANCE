namespace APS_SORTS_PERFORMANCE.Algorithms
{
    /// <summary>
    /// Contract for sorting algorithms evaluated by the benchmark engine.
    /// </summary>
    public interface ISortingAlgorithm
    {
        string Name { get; }

        string TimeComplexityBest { get; }

        string TimeComplexityAverage { get; }

        string TimeComplexityWorst { get; }

        string SpaceComplexity { get; }

        void Sort(int[] array);
    }
}
