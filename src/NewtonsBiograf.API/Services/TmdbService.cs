using System.Text.Json;

namespace NewtonsBiograf.API.Services;

// A simplified movie result from TMDB, containing only what the admin UI needs
// to pre-fill the "create movie" form.
public class TmdbMovieResult
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? PosterUrl { get; set; }
    public string ReleaseYear { get; set; } = string.Empty;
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

    // TMDB serves poster images from this fixed CDN path; the API only returns
    // the relative path (e.g. "/abc123.jpg"), which we prepend this to.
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
        var url = $"{_baseUrl}/search/movie?api_key={_apiKey}&query={Uri.EscapeDataString(title)}";
        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"TMDB request failed with status {response.StatusCode}.");
        }

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        var results = new List<TmdbMovieResult>();

        foreach (var item in doc.RootElement.GetProperty("results").EnumerateArray())
        {
            var posterPath = item.TryGetProperty("poster_path", out var posterProp) && posterProp.ValueKind != JsonValueKind.Null
                ? posterProp.GetString()
                : null;

            var releaseDate = item.TryGetProperty("release_date", out var dateProp)
                ? dateProp.GetString() ?? ""
                : "";

            results.Add(new TmdbMovieResult
            {
                Title = item.GetProperty("title").GetString() ?? "",
                Description = item.TryGetProperty("overview", out var overviewProp)
                    ? overviewProp.GetString() ?? ""
                    : "",
                PosterUrl = posterPath is not null ? $"{PosterBaseUrl}{posterPath}" : null,
                ReleaseYear = releaseDate.Length >= 4 ? releaseDate[..4] : ""
            });
        }

        return results;
    }
}