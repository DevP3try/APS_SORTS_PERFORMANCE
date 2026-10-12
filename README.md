# Performance Analysis of Sorting Algorithms in C#

> Projeto desenvolvido como parte das **Atividades Práticas Supervisionadas (APS)** do curso de **Ciência da Computação da Universidade Paulista (UNIP)**. O sistema avalia, compara e analisa empiricamente a eficiência de diferentes algoritmos de ordenação utilizando grandes massas de dados externos.

---

## Sobre o Projeto

O objetivo principal deste projeto é implementar, isolar e analisar o desempenho computacional de algoritmos de ordenação clássicos. Para garantir o rigor científico e técnico exigido pelo edital acadêmico:
- **Isolamento de Custo:** A leitura e o carregamento dos ficheiros externos em disco (`.txt`) são executados estritamente **fora** do cronómetro.
- **Alta Precisão de Medição:** Utilização da classe `Stopwatch` baseada em *ticks* (`ElapsedTicks` e `Stopwatch.Frequency`) para capturar tempos em escala de microssegundos/milissegundos decimais, superando as limitações de hardware moderno ("0 ms").
- **Robustez de Dados:** Tratamento e filtragem de massa de dados utilizando `LINQ` para ignorar linhas vazias ou formatações inválidas.

---

## Algoritmos Implementados

O projeto conta com uma arquitetura modular em C#, contendo exatamente os três métodos oficiais escolhidos para a análise comparativa:

1. **Selection Sort:** Abordagem iterativa baseada na seleção do menor elemento, com complexidade quadrática $O(N^2)$.
2. **Merge Sort:** Algoritmo eficiente baseado na técnica de divisão e conquista (*Divide and Conquer*), com complexidade $O(N \log N)$.
3. **Bucket Sort:** Abordagem de distribuição em baldes, ideal para cenários de ordenação por distribuição de valores numéricos.

---
