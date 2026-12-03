using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Core.Algorithms.Implementations;

public class BruteForceSort : SortingAlgorithm
{
    public override SortingAlgorithmType Type => SortingAlgorithmType.BruteForce;

    // Iterations = one full scan of the input per output position
    protected override void Sort(int[] array)
    {
        int n = array.Length;
        int[] output = new int[n];
        bool[] used = new bool[n];

        for (int outIndex = 0; outIndex < n; outIndex++)
        {
            Iterations++;

            int smallest = -1;
            for (int i = 0; i < n; i++)
            {
                if (!used[i] && (smallest == -1 || array[i] < array[smallest]))
                {
                    smallest = i;
                }
            }

            used[smallest] = true;
            output[outIndex] = array[smallest];
        }

        Array.Copy(output, array, n);
    }
}