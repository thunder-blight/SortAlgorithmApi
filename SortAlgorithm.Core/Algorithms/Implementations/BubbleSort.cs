using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Core.Algorithms.Implementations;

public class BubbleSort : SortingAlgorithm
{
    public override SortingAlgorithmType Type => SortingAlgorithmType.Bubble;

    protected override void Sort(int[] array)
    {
        bool swapped;

        do
        {
            swapped = false;

            for (int i = 0; i < array.Length - 1; i++)
            {
                if (array[i] > array[i + 1])
                {
                    (array[i], array[i + 1]) = (array[i + 1], array[i]);
                    Iterations++;
                    swapped = true;
                }
            }
        } while (swapped);
    }
}

