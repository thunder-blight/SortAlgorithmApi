using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Core.Algorithms.Implementations;

public class HeapSort : SortingAlgorithm
{
    public override SortingAlgorithmType Type => SortingAlgorithmType.Heap;

    // Iterations = 1 for building the heap + 1 per extraction
    protected override void Sort(int[] array)
    {
        int n = array.Length;
        if (n < 2)
        {
            return;
        }

        Iterations++;
        for (int i = n / 2 - 1; i >= 0; i--)
        {
            SiftDown(array, i, n);
        }

        for (int end = n - 1; end > 0; end--)
        {
            Iterations++;
            (array[0], array[end]) = (array[end], array[0]);
            SiftDown(array, 0, end);
        }
    }

    private static void SiftDown(int[] array, int root, int size)
    {
        while (true)
        {
            int largest = root;
            int left = 2 * root + 1;
            int right = left + 1;

            if (left < size && array[left] > array[largest])
            {
                largest = left;
            }

            if (right < size && array[right] > array[largest])
            {
                largest = right;
            }

            if (largest == root)
            {
                return;
            }

            (array[root], array[largest]) = (array[largest], array[root]);
            root = largest;
        }
    }
}