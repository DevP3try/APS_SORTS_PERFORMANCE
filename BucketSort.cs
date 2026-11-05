namespace APS_SORTS_PERFORMANCE
{
    public static class BucketSort
    {
        // Ordena o vetor usando Bucket Sort (ordenação in-place no vetor recebido).
        // Cada balde é ordenado com Insertion Sort.
        public static void Ordenar(int[] vetor)
        {
            int n = vetor.Length;
            if (n < 2) return;

            // 1. Descobre o menor e o maior valor para normalizar os índices
            int min = vetor[0];
            int max = vetor[0];
            for (int i = 1; i < n; i++)
            {
                if (vetor[i] < min) min = vetor[i];
                if (vetor[i] > max) max = vetor[i];
            }

            // Todos os valores iguais: já está ordenado
            if (min == max) return;

            // 2. Número de baldes próximo de n (nunca um balde por valor possível)
            int k = n;
            long faixa = (long)max - min + 1;

            // 3. Conta quantos elementos caem em cada balde
            int[] inicio = new int[k + 1];
            for (int i = 0; i < n; i++)
            {
                int b = IndiceBalde(vetor[i], min, faixa, k);
                inicio[b + 1]++;
            }

            // 4. Soma acumulada: define onde cada balde começa no vetor auxiliar
            for (int b = 0; b < k; b++)
                inicio[b + 1] += inicio[b];

            // 5. Distribui os elementos nos baldes (vetor auxiliar)
            int[] aux = new int[n];
            int[] posicao = new int[k];
            for (int i = 0; i < n; i++)
            {
                int b = IndiceBalde(vetor[i], min, faixa, k);
                aux[inicio[b] + posicao[b]] = vetor[i];
                posicao[b]++;
            }

            // 6. Ordena cada balde com Insertion Sort
            for (int b = 0; b < k; b++)
                InsertionBalde(aux, inicio[b], inicio[b + 1] - 1);

            // 7. Copia o resultado de volta para o vetor original
            Array.Copy(aux, vetor, n);
        }

        // Calcula o índice do balde usando long para evitar estouro de int
        private static int IndiceBalde(int valor, int min, long faixa, int k)
        {
            return (int)(((long)valor - min) * k / faixa);
        }

        // Insertion Sort aplicado apenas ao trecho [esq, dir] do vetor
        private static void InsertionBalde(int[] v, int esq, int dir)
        {
            for (int i = esq + 1; i <= dir; i++)
            {
                int chave = v[i];
                int j = i - 1;
                while (j >= esq && v[j] > chave)
                {
                    v[j + 1] = v[j];
                    j--;
                }
                v[j + 1] = chave;
            }
        }
    }
}