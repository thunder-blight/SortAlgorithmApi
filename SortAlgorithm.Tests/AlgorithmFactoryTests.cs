using SortAlgorithm.Core.Algorithms;
using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Tests;

public class AlgorithmFactoryTests
{
    public static IEnumerable<object[]> AllTypes() =>
        Enum.GetValues<SortingAlgorithmType>().Select(t => new object[] { t });

    [Theory]
    [MemberData(nameof(AllTypes))]
    public void Every_enum_value_has_an_implementation(SortingAlgorithmType type)
    {
        SortingAlgorithm algorithm = AlgorithmFactory.Create(type);

        Assert.Equal(type, algorithm.Type);
    }

    [Fact]
    public void Creates_a_new_instance_each_time()
    {
        var first = AlgorithmFactory.Create(SortingAlgorithmType.Bubble);
        var second = AlgorithmFactory.Create(SortingAlgorithmType.Bubble);

        Assert.NotSame(first, second);
    }
}