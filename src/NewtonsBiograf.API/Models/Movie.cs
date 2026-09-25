namespace NewtonsBiograf.API.Models; 
public class Movie
{
    public Movie(int id, string title, string description, string genre, int durationMinutes, int ageRating, string? posterUrl = null)
    {
        Id = id;
        Title = title;
        Description = description;
        Genre = genre;
        DurationMinutes = durationMinutes;
        AgeRating = ageRating;
        PosterUrl = posterUrl;
    }

    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int AgeRating { get; set; }
    public string Genre { get; set; }
    public int DurationMinutes { get; set; }
    public string? PosterUrl { get; set; }

}