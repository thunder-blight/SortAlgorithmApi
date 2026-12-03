using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Core.Algorithms.Implementations;

public class MergeSort : SortingAlgorithm
{
    public override SortingAlgorithmType Type => SortingAlgorithmType.Merge;

    // Iterations = number of merge levels (runs of width 1, 2, 4, ...)
    protected override void Sort(int[] array)
    {
        int n = array.Length;
        int[] buffer = new int[n];

        for (int width = 1; width < n; width *= 2)
        {
            Iterations++;

            for (int left = 0; left < n; left += 2 * width)
            {
                int mid = Math.Min(left + width, n);
                int right = Math.Min(left + 2 * width, n);
                Merge(array, buffer, left, mid, right);
            }
        }
    }

    private static void Merge(int[] array, int[] buffer, int left, int mid, int right)
    {
        int i = left;
        int j = mid;
        int k = left;

        while (i < mid && j < right)
        {
            buffer[k++] = array[i] <= array[j] ? array[i++] : array[j++];
        }

        while (i < mid)
        {
            buffer[k++] = array[i++];
        }

        while (j < right)
        {
            buffer[k++] = array[j++];
        }

        Array.Copy(buffer, left, array, left, right - left);
    }
}