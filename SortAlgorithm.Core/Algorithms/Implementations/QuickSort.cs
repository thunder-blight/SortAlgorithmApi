using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Core.Algorithms.Implementations;

public class QuickSort : SortingAlgorithm
{
    public override SortingAlgorithmType Type => SortingAlgorithmType.Quick;

    // Iterations = deepest partition level reached (pivot is the last element)
    protected override void Sort(int[] array)
    {
        SortRange(array, 0, array.Length - 1, 1);
    }

    private void SortRange(int[] array, int low, int high, int level)
    {
        if (low >= high)
        {
            return;
        }

        Iterations = Math.Max(Iterations, level);

        int pivotIndex = Partition(array, low, high);

        SortRange(array, low, pivotIndex - 1, level + 1);
        SortRange(array, pivotIndex + 1, high, level + 1);
    }

    private static int Partition(int[] array, int low, int high)
    {
        int pivot = array[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (array[j] <= pivot)
            {
                i++;
                (array[i], array[j]) = (array[j], array[i]);
            }
        }

        (array[i + 1], array[high]) = (array[high], array[i + 1]);
        return i + 1;
    }
}