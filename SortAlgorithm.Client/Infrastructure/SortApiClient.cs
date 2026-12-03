using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using SortAlgorithm.Core.Common;
using SortAlgorithm.Core.Models;

namespace SortAlgorithm.Client.Infrastructure;

public class SortApiClient
{
    // Must match the port the API runs on (see launchSettings.json)
    private const string BaseAddress = "http://localhost:5296";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        // The API sends and expects enums as names ("Bubble"), not numbers
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _http = new() { BaseAddress = new Uri(BaseAddress) };

    public async Task<SortResponse> SortAsync(int[] numbers, SortingAlgorithmType algorithm)
    {
        var request = new SortRequest(numbers, algorithm);

        using HttpResponseMessage response = await _http.PostAsJsonAsync("api/sort", request, JsonOptions);

        if (response.StatusCode == HttpStatusCode.NotImplemented)
        {
            throw new NotSupportedException(await ReadErrorAsync(response));
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(await ReadErrorAsync(response));
        }

        SortResponse? result = await response.Content.ReadFromJsonAsync<SortResponse>(JsonOptions);
        return result ?? throw new HttpRequestException("The API returned an empty response.");
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        try
        {
            using JsonDocument doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (doc.RootElement.TryGetProperty("error", out JsonElement error))
            {
                return error.GetString() ?? "Unknown error.";
            }
        }
        catch (JsonException)
        {
            // Response wasn't JSON, fall through to the generic message
        }

        return $"Request failed with status {(int)response.StatusCode}.";
    }
}