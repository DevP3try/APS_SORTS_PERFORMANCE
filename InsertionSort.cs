namespace APS_SORTS_PERFORMANCE
{
    public static class InsertionSort
    {
        // Método estático que recebe o vetor de inteiros
        public static void Ordenar(int[] vetor)
        {
            int n = vetor.Length;
            
            for (int i = 1; i < n; i++)
            {
                int chave = vetor[i];
                int j = i - 1;

                // Move os elementos maiores que a chave para a frente
                while (j >= 0 && vetor[j] > chave)
                {
                    vetor[j + 1] = vetor[j];
                    j = j - 1;
                }
                
                // Insere a chave na posição correta
                vetor[j + 1] = chave;
            }
        }
    }
}
