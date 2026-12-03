using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Core.Algorithms.Implementations;

public class InsertionSort : SortingAlgorithm
{
    public override SortingAlgorithmType Type => SortingAlgorithmType.Insertion;
    
    // Iterations = one per outer loop step (each element inserted into the sorted selection)
    protected override void Sort(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            Iterations++;

            int key = array[i];
            int j = i - 1;

            while (j >= 0 && array[j] > key)
            {
                array[j + 1] = array[j];
                j--;
            }
            
            array[j + 1] = key;
        }
    }
}