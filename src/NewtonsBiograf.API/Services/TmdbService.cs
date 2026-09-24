using System.Text.Json;

namespace NewtonsBiograf.API.Services;

public class TmdbMovieResult
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? PosterUrl { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
}

public interface ITmdbService
{
    Task<IEnumerable<TmdbMovieResult>> SearchMoviesAsync(string title);
}

public class TmdbService : ITmdbService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _baseUrl;

    private const string PosterBaseUrl = "https://image.tmdb.org/t/p/w500";

    public TmdbService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Tmdb:ApiKey"]
            ?? throw new InvalidOperationException("Tmdb:ApiKey is not configured.");
        _baseUrl = configuration["Tmdb:BaseUrl"] ?? "https://api.themoviedb.org/3";
    }

    public async Task<IEnumerable<TmdbMovieResult>> SearchMoviesAsync(string title)
    {
        var searchUrl = $"{_baseUrl}/search/movie?api_key={_apiKey}&query={Uri.EscapeDataString(title)}";
        var searchResponse = await _httpClient.GetAsync(searchUrl);

        if (!searchResponse.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"TMDB request failed with status {searchResponse.StatusCode}.");
        }

        var searchJson = await searchResponse.Content.ReadAsStringAsync();
        using var searchDoc = JsonDocument.Parse(searchJson);

        var results = new List<TmdbMovieResult>();

        // Only fetch full details (genre, runtime) for the top few results, to avoid
        // firing off a lot of extra requests for a single search.
        const int maxDetailedResults = 5;
        int count = 0;

        foreach (var item in searchDoc.RootElement.GetProperty("results").EnumerateArray())
        {
            if (count >= maxDetailedResults) break;
            count++;

            var id = item.GetProperty("id").GetInt32();
            var posterPath = item.TryGetProperty("poster_path", out var posterProp) && posterProp.ValueKind != JsonValueKind.Null
                ? posterProp.GetString()
                : null;
            
            // Fetch details for genre name(s) and runtime, which the search endpoint doesn't include.
            var (genre, durationMinutes) = await GetMovieDetailsAsync(id);

            results.Add(new TmdbMovieResult
            {
                Title = item.GetProperty("title").GetString() ?? "",
                Description = item.TryGetProperty("overview", out var overviewProp)
                    ? overviewProp.GetString() ?? ""
                    : "",
                PosterUrl = posterPath is not null ? $"{PosterBaseUrl}{posterPath}" : null,
                Genre = genre,
                DurationMinutes = durationMinutes
            });
        }

        return results;
    }

    // Fetches a single movie's details for its primary genre name and runtime in minutes.
    private async Task<(string Genre, int DurationMinutes)> GetMovieDetailsAsync(int movieId)
    {
        var url = $"{_baseUrl}/movie/{movieId}?api_key={_apiKey}";
        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            return ("", 0);
        }

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var genre = "";
        if (root.TryGetProperty("genres", out var genresProp) && genresProp.GetArrayLength() > 0)
        {
            genre = genresProp[0].GetProperty("name").GetString() ?? "";
        }

        var runtime = root.TryGetProperty("runtime", out var runtimeProp) && runtimeProp.ValueKind == JsonValueKind.Number
            ? runtimeProp.GetInt32()
            : 0;

        return (genre, runtime);
    }
}