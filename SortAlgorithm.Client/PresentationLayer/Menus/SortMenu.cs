using SortAlgorithm.Client.Infrastructure;
using SortAlgorithm.Core.Common;
using SortAlgorithm.Core.Models;

namespace SortAlgorithm.Client.PresentationLayer.Menus;

public class SortMenu
{
    private readonly SortApiClient _apiClient = new();

    public async Task RunAsync()
    {
        int[] numbers = ReadArray();
        SortingAlgorithmType algorithm = ReadAlgorithm();

        try
        {
            SortResponse result = await _apiClient.SortAsync(numbers, algorithm);
            DisplayResult(numbers, algorithm, result);
        }
        catch (NotSupportedException ex)
        {
            Console.WriteLine();
            Console.WriteLine(ex.Message);
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Could not complete the request: {ex.Message}");
            Console.WriteLine("Is the API running?");
        }
    }

    private static void DisplayResult(int[] original, SortingAlgorithmType algorithm, SortResponse result)
    {
        double seconds = result.ElapsedMicroseconds / 1_000_000;

        Console.WriteLine();
        Console.WriteLine($"Algorithm:  {GetDisplayName(algorithm)}");
        Console.WriteLine($"Original:   [{string.Join(", ", original)}]");
        Console.WriteLine($"Sorted:     [{string.Join(", ", result.SortedArray)}]");
        Console.WriteLine($"Iterations: {result.Iterations}");
        Console.WriteLine($"Time:       {seconds:F9} s ({result.ElapsedMicroseconds:F1} µs)");
    }

    private static int[] ReadArray()
    {
        while (true)
        {
            Console.Write("Enter whole numbers separated by spaces: ");
            string? line = Console.ReadLine();

            string[] parts = (line ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                Console.WriteLine("Please enter at least one number.");
                continue;
            }

            var numbers = new List<int>();
            bool allValid = true;

            foreach (string part in parts)
            {
                if (int.TryParse(part, out int value))
                {
                    numbers.Add(value);
                }
                else
                {
                    Console.WriteLine($"'{part}' is not a whole number. Try again.");
                    allValid = false;
                    break;
                }
            }

            if (allValid)
            {
                return numbers.ToArray();
            }
        }
    }

    private static SortingAlgorithmType ReadAlgorithm()
    {
        SortingAlgorithmType[] algorithms = Enum.GetValues<SortingAlgorithmType>();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Choose a sorting algorithm:");
            for (int i = 0; i < algorithms.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {GetDisplayName(algorithms[i])}");
            }

            Console.Write("Enter a number: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= algorithms.Length)
            {
                return algorithms[choice - 1];
            }

            Console.WriteLine($"Please enter a number between 1 and {algorithms.Length}.");
        }
    }

    private static string GetDisplayName(SortingAlgorithmType algorithm) => algorithm switch
    {
        SortingAlgorithmType.Bubble => "Bubble sort",
        SortingAlgorithmType.Insertion => "Insertion sort",
        SortingAlgorithmType.Selection => "Selection sort",
        SortingAlgorithmType.Merge => "Merge sort",
        SortingAlgorithmType.Quick => "Quick sort",
        SortingAlgorithmType.Heap => "Heap sort",
        SortingAlgorithmType.BruteForce => "Linear sort (brute force)",
        _ => algorithm.ToString()
    };
}