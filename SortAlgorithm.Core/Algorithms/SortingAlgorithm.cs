using System.Diagnostics;
using SortAlgorithm.Core.Common;
using SortAlgorithm.Core.Models;

namespace SortAlgorithm.Core.Algorithms;

public abstract class SortingAlgorithm
{
    public abstract SortingAlgorithmType Type { get; }
    
    //Attributes filled in by a run
    public int Iterations { get; protected set; }
    public TimeSpan Elapsed { get; protected set; }

    /// <summary>
    /// Sorts a copy of the input (the original is never modified),
    /// timing only the core logic.
    /// </summary>
    public SortResult Run(int[] input)
    {
        int[] array = (int[])input.Clone();
        Iterations = 0;
        
        var stopwatch = Stopwatch.StartNew();
        Sort(array);
        stopwatch.Stop();
        
        Elapsed = stopwatch.Elapsed;
        return new SortResult(Type, array, Iterations, Elapsed);
    }
    
    /// <summary>
    /// The core logic. Sorts the array in place and increments Iterations
    /// once per full pass through the array.
    /// </summary>
    protected abstract void Sort(int[] array);
}

