using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Core.Algorithms;

public static class AlgorithmFactory
{
    // Built once, the first time the factory is used
    private static readonly Dictionary<SortingAlgorithmType, Type> AlgorithmTypes = Discover();

    public static SortingAlgorithm Create(SortingAlgorithmType type)
    {
        if (!AlgorithmTypes.TryGetValue(type, out Type? algorithmType))
        {
            throw new NotSupportedException($"{type} sort is not implemented yet.");
        }

        // A fresh instance every time, so each run has its own Iterations/Elapsed
        return (SortingAlgorithm)Activator.CreateInstance(algorithmType)!;
    }

    private static Dictionary<SortingAlgorithmType, Type> Discover()
    {
        var map = new Dictionary<SortingAlgorithmType, Type>();

        IEnumerable<Type> algorithmClasses = typeof(SortingAlgorithm).Assembly
            .GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(SortingAlgorithm)));

        foreach (Type algorithmClass in algorithmClasses)
        {
            // Make one throwaway instance just to read which enum value it claims
            var sample = (SortingAlgorithm)Activator.CreateInstance(algorithmClass)!;

            if (!map.TryAdd(sample.Type, algorithmClass))
            {
                throw new InvalidOperationException(
                    $"Two algorithm classes both claim {sample.Type}: {map[sample.Type].Name} and {algorithmClass.Name}.");
            }
        }

        return map;
    }
}