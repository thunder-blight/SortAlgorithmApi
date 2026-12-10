using SortAlgorithm.Core.Algorithms;
using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Tests;

public class SortingCorrectnessTests
{
    private static readonly int[][] SampleArrays =
    {
        new int[] { },
        new[] { 7 },
        new[] { 1, 2, 3, 4 },
        new[] { 4, 3, 2, 1 },
        new[] { 5, 3, 8, 1, 2 },
        new[] { 3, 3, 1, 2, 1 },
        new[] { -5, 10, 0, -2, 7 },
        new[] { int.MinValue, 0, int.MaxValue, -1 }
    };

    public static IEnumerable<object[]> Cases() =>
        from type in Enum.GetValues<SortingAlgorithmType>()
        from array in SampleArrays
        select new object[] { type, array };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Sorts_correctly(SortingAlgorithmType type, int[] input)
    {
        SortingAlgorithm algorithm = AlgorithmFactory.Create(type);

        var result = algorithm.Run(input);

        Assert.Equal(input.OrderBy(x => x).ToArray(), result.SortedArray);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Does_not_modify_the_original_array(SortingAlgorithmType type, int[] input)
    {
        int[] copy = (int[])input.Clone();

        AlgorithmFactory.Create(type).Run(input);

        Assert.Equal(copy, input);
    }
}