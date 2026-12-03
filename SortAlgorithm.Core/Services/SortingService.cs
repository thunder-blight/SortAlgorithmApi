using SortAlgorithm.Core.Algorithms;
using SortAlgorithm.Core.Common;
using SortAlgorithm.Core.Models;

namespace SortAlgorithm.Core.Services;

public class SortingService
{
    public SortResult Sort(int[] input, SortingAlgorithmType type)
    {
        SortingAlgorithm algorithm = AlgorithmFactory.Create(type);
        return algorithm.Run(input);
    }
}

