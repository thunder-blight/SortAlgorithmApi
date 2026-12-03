using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Core.Algorithms.Implementations;

public class SelectionSort : SortingAlgorithm
{
    public override SortingAlgorithmType Type => SortingAlgorithmType.Selection;

    // Iterations = one per outer loop step (each scan for the smallest remaining element)
    protected override void Sort(int[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            Iterations++;

            int minIndex = i;
            for (int j = i + 1; j < array.Length; j++)
            {
                if (array[j] < array[minIndex])
                {
                    minIndex = j;
                }
            }

            if (minIndex != i)
            {
                (array[i], array[minIndex]) = (array[minIndex], array[i]);
            }
        }
    }
}