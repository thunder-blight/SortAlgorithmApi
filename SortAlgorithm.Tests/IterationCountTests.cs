using SortAlgorithm.Core.Algorithms;
using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Tests;

public class IterationCountTests
{
    [Theory]
    // 5 3 8 1 2
    [InlineData(SortingAlgorithmType.Bubble, new[] { 5, 3, 8, 1, 2 }, 7)]
    [InlineData(SortingAlgorithmType.Insertion, new[] { 5, 3, 8, 1, 2 }, 4)]
    [InlineData(SortingAlgorithmType.Selection, new[] { 5, 3, 8, 1, 2 }, 4)]
    [InlineData(SortingAlgorithmType.Merge, new[] { 5, 3, 8, 1, 2 }, 3)]
    [InlineData(SortingAlgorithmType.Quick, new[] { 5, 3, 8, 1, 2 }, 3)]
    [InlineData(SortingAlgorithmType.Heap, new[] { 5, 3, 8, 1, 2 }, 5)]
    [InlineData(SortingAlgorithmType.BruteForce, new[] { 5, 3, 8, 1, 2 }, 5)]
    // 1 2 3 4 (already sorted)
    [InlineData(SortingAlgorithmType.Bubble, new[] { 1, 2, 3, 4 }, 0)]
    [InlineData(SortingAlgorithmType.Insertion, new[] { 1, 2, 3, 4 }, 3)]
    [InlineData(SortingAlgorithmType.Selection, new[] { 1, 2, 3, 4 }, 3)]
    [InlineData(SortingAlgorithmType.Merge, new[] { 1, 2, 3, 4 }, 2)]
    [InlineData(SortingAlgorithmType.Quick, new[] { 1, 2, 3, 4 }, 3)]
    [InlineData(SortingAlgorithmType.Heap, new[] { 1, 2, 3, 4 }, 4)]
    [InlineData(SortingAlgorithmType.BruteForce, new[] { 1, 2, 3, 4 }, 4)]
    // 7 (single element)
    [InlineData(SortingAlgorithmType.Bubble, new[] { 7 }, 0)]
    [InlineData(SortingAlgorithmType.Insertion, new[] { 7 }, 0)]
    [InlineData(SortingAlgorithmType.Selection, new[] { 7 }, 0)]
    [InlineData(SortingAlgorithmType.Merge, new[] { 7 }, 0)]
    [InlineData(SortingAlgorithmType.Quick, new[] { 7 }, 0)]
    [InlineData(SortingAlgorithmType.Heap, new[] { 7 }, 0)]
    [InlineData(SortingAlgorithmType.BruteForce, new[] { 7 }, 1)]
    public void Reports_expected_iterations(SortingAlgorithmType type, int[] input, int expected)
    {
        var result = AlgorithmFactory.Create(type).Run(input);

        Assert.Equal(expected, result.Iterations);
    }

    [Theory]
    [InlineData(SortingAlgorithmType.Bubble)]
    [InlineData(SortingAlgorithmType.Quick)]
    public void Running_twice_on_one_instance_resets_iterations(SortingAlgorithmType type)
    {
        SortingAlgorithm algorithm = AlgorithmFactory.Create(type);
        int[] input = { 5, 3, 8, 1, 2 };

        int first = algorithm.Run(input).Iterations;
        int second = algorithm.Run(input).Iterations;

        Assert.Equal(first, second);
    }
}