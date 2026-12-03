using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Core.Models;

public record SortResult(
    SortingAlgorithmType Algorithm,
    int[] SortedArray,
    int Iterations,
    TimeSpan Elapsed);

