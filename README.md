# SortAlgorithmApi
![CI](https://github.com/thunder-blight/SortAlgorithmApi/actions/workflows/ci.yml/badge.svg)

![CI](https://github.com/thunder-blight/SortAlgorithmApi/actions/workflows/ci.yml/badge.svg)

A C# Web API and console client for running sorting algorithms and comparing them. Send in an unsorted array, pick an algorithm, and get back the sorted array, an iteration count and how long the sort took.

I built this to practise the algorithms from my university algorithms course and to get more comfortable with layered .NET projects.

## Features

- Seven sorting algorithms: bubble, insertion, selection, merge, quick, heap and a brute force (linear) sort
- A REST API with Swagger docs
- An interactive console client that talks to the API
- Each run reports the sorted array, iteration count and time in microseconds
- Adding a new algorithm takes one new class. The factory finds it automatically
- Unit tests that run every algorithm against the same set of arrays
- A Bruno collection for testing the API

## Tech stack

- C# and .NET 8
- ASP.NET Core Web API (controllers)
- Swashbuckle (Swagger UI)
- xUnit (tests)
- Bruno (API request collection)

## Project structure

```
SortAlgorithmApi/
├── SortAlgorithm.Core/              # Shared class library
│   ├── Common/                      # SortingAlgorithmType enum
│   ├── Models/                      # SortRequest, SortResponse, SortResult
│   ├── Algorithms/
│   │   ├── SortingAlgorithm.cs      # Abstract base class (timing, iteration count)
│   │   ├── AlgorithmFactory.cs      # Finds algorithms by reflection
│   │   └── Implementations/         # One class per algorithm
│   └── Services/                    # SortingService
├── SortAlgorithm.Api/               # ASP.NET Core Web API
│   └── Controllers/                 # SortController
├── SortAlgorithm.Client/            # Console client
│   ├── Infrastructure/              # SortApiClient (HTTP calls)
│   └── PresentationLayer/Menus/     # SortMenu
├── SortAlgorithm.Tests/             # xUnit tests
├── bruno/                           # Bruno API collection
└── SortAlgorithmApi.sln
```

## How the algorithms work

Every algorithm extends the abstract `SortingAlgorithm` class. The base class copies the input, times the run and returns the result. Each subclass only supplies its core sorting logic and counts its own iterations.

| Algorithm | What counts as an iteration |
|---|---|
| Bubble | Each swap |
| Insertion | Each element inserted into the sorted section |
| Selection | Each scan for the smallest remaining element |
| Merge | Each merge level (runs of 1, 2, 4, ...) |
| Quick | The deepest partition level reached (last element as pivot) |
| Heap | One for building the heap, plus one per extraction |
| Brute force | One full scan of the input per output position |

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the API

```bash
dotnet run --project SortAlgorithm.Api
```

The API listens on `http://localhost:5296`. Swagger UI is at `http://localhost:5296/swagger`.

### Run the console client

With the API running, open a second terminal:

```bash
dotnet run --project SortAlgorithm.Client
```

Enter whole numbers separated by spaces, then choose an algorithm from the menu.

## API endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/sort/algorithms` | List the available algorithm names |
| POST | `/api/sort` | Sort an array with the chosen algorithm |

### Example

Request:

```json
POST /api/sort
{
  "numbers": [5, 3, 8, 1, 2],
  "algorithm": "Bubble"
}
```

Response:

```json
{
  "algorithm": "Bubble",
  "sortedArray": [1, 2, 3, 5, 8],
  "iterations": 7,
  "elapsedMicroseconds": 4.2
}
```

The elapsed time varies from run to run. An empty `numbers` array returns `400 Bad Request`.

## Tests

The tests live in `SortAlgorithm.Tests` and use xUnit. Run them from the repo root:

```bash
dotnet test
```

They check that:

- Every algorithm sorts correctly on the same set of arrays (empty, single element, already sorted, reversed, duplicates, negatives and extreme values)
- The original input array is never modified
- Every value in `SortingAlgorithmType` has a matching implementation
- Each algorithm reports the expected iteration count on known inputs

The correctness tests loop over every enum value, so a new algorithm is covered as soon as it exists.

## API collection (Bruno)

The `bruno/` folder holds a [Bruno](https://www.usebruno.com) collection for testing the API. Swagger is still available at `/swagger`. The Bruno collection adds saved requests that you can run all at once.

To use it:

1. Start the API with `dotnet run --project SortAlgorithm.Api`.
2. In Bruno, open the `bruno` folder as a collection.
3. Select the `local` environment. It sets `baseUrl` to `http://localhost:5296`.
4. Open the collection runner and run the collection.

The collection has three requests: list the algorithms, sort an array with bubble sort, and send an empty array (which should return `400`).

## Adding a new algorithm

1. Add a value to `SortingAlgorithmType` in `SortAlgorithm.Core/Common`.
2. Add a class in `SortAlgorithm.Core/Algorithms/Implementations` that extends `SortingAlgorithm`, sets `Type` and overrides `Sort`.
3. Add its display name to the `GetDisplayName` switch in `SortMenu`.
4. Optionally add expected iteration counts to `IterationCountTests`.

No factory changes are needed.

## Roadmap

- Serve display names from the API so the client menu needs no per-algorithm edits
