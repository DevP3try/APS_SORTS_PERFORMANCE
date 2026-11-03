namespace APS_SORTS_PERFORMANCE
{
    public static class SelectionSort
    {
        public static void Ordenar(int[] vetor)
        {
            for (int i = 0; i < vetor.Length - 1; i++)
            {
                int indiceMenor = i;

                for (int j = i + 1; j < vetor.Length; j++)
                {
                    if (vetor[j] < vetor[indiceMenor])
                        indiceMenor = j;
                }

                if (indiceMenor != i)
                {
                    int temporario = vetor[i];
                    vetor[i] = vetor[indiceMenor];
                    vetor[indiceMenor] = temporario;
                }
            }
        }
    }
}

//selection sort
