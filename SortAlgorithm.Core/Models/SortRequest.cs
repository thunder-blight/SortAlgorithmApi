using SortAlgorithm.Core.Common;

namespace SortAlgorithm.Core.Models;

public record SortRequest(int[] Numbers, SortingAlgorithmType Algorithm);