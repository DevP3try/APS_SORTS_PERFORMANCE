
namespace APS_SORTS_PERFORMANCE
{
    public static class MergeSort
    {
        public static void Ordenar(int[] vetor)
        {
            if (vetor == null)
                throw new ArgumentNullException(nameof(vetor));

            if (vetor.Length <= 1)
                return;

            int[] auxiliar = new int[vetor.Length];

            Dividir(vetor, auxiliar, 0, vetor.Length - 1);
        }

        private static void Dividir(int[] vetor, int[] auxiliar, int inicio, int fim)
        {
            if (inicio >= fim)
                return;

           int meio = inicio + (fim - inicio) / 2;

            Dividir(vetor, auxiliar, inicio, meio);
            Dividir(vetor, auxiliar, meio + 1, fim);

            Intercalar(vetor, auxiliar, inicio, meio, fim);
        }

        private static void Intercalar(int[] vetor, int[] auxiliar, int inicio, int meio, int fim)
        {
            int esquerda = inicio;
            int direita = meio + 1;
            int posicao = inicio;

            while (esquerda <= meio && direita <= fim)
            {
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

            for (int i = inicio; i <= fim; i++)
            {
                vetor[i] = auxiliar[i];
            }
        }
    }
}
