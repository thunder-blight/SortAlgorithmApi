namespace SortAlgorithm.Core.Models;

public record SortResponse(
    string Algorithm,
    int[] SortedArray,
    int Iterations,
    double ElapsedMicroseconds)
{
    public static SortResponse From(SortResult result) => new(
        result.Algorithm.ToString(),
        result.SortedArray,
        result.Iterations,
        result.Elapsed.TotalMilliseconds * 1000);
}