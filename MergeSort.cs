
namespace APS_SORTS_PERFORMANCE
{
    // Merge Sort (divisão e conquista): O(n log n) no melhor, médio e pior caso.
    // Ordena o vetor recebido no próprio lugar (in-place do ponto de vista de quem chama).
    public static class MergeSort
    {
        public static void Ordenar(int[] vetor)
        {
            if (vetor == null)
                throw new ArgumentNullException(nameof(vetor));

            if (vetor.Length <= 1)
                return;

            // Vetor auxiliar alocado uma única vez e reaproveitado em todas as
            // intercalações, em vez de criar um vetor novo a cada chamada recursiva.
            int[] auxiliar = new int[vetor.Length];

            Dividir(vetor, auxiliar, 0, vetor.Length - 1);
        }

        // Divide recursivamente o intervalo [inicio, fim] ao meio até restarem
        // subvetores de 1 elemento (já ordenados) e então os intercala.
        private static void Dividir(int[] vetor, int[] auxiliar, int inicio, int fim)
        {
            if (inicio >= fim)
                return;

            // Equivale a (inicio + fim) / 2, mas sem risco de estouro de int.
            int meio = inicio + (fim - inicio) / 2;

            Dividir(vetor, auxiliar, inicio, meio);
            Dividir(vetor, auxiliar, meio + 1, fim);

            Intercalar(vetor, auxiliar, inicio, meio, fim);
        }

        // Intercala as metades ordenadas [inicio, meio] e [meio+1, fim] em O(n).
        private static void Intercalar(int[] vetor, int[] auxiliar, int inicio, int meio, int fim)
        {
            int esquerda = inicio;
            int direita = meio + 1;
            int posicao = inicio;

            while (esquerda <= meio && direita <= fim)
            {
                // "<=" (e não "<") mantém a ordem relativa de elementos iguais: algoritmo estável.
                if (vetor[esquerda] <= vetor[direita])
                {
                    auxiliar[posicao] = vetor[esquerda];
                    esquerda++;
                }
                else
                {
                    auxiliar[posicao] = vetor[direita];
                    direita++;
                }

                posicao++;
            }

            // Apenas uma das metades ainda terá sobras; copia o restante dela.
            while (esquerda <= meio)
            {
                auxiliar[posicao] = vetor[esquerda];
                esquerda++;
                posicao++;
            }

            while (direita <= fim)
            {
                auxiliar[posicao] = vetor[direita];
                direita++;
                posicao++;
            }

            // Devolve o trecho intercalado para o vetor original.
            for (int i = inicio; i <= fim; i++)
            {
                vetor[i] = auxiliar[i];
            }
        }
    }
}
