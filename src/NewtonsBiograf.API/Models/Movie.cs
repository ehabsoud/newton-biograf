namespace NewtonsBiograf.API.Models; 
public class Movie
{
    public Movie(int id, string title, string description, DateTime releaseDate, string genre, int durationMinutes, int ageRating)
    {
        Id = id;
        Title = title;
        Description = description;
        ReleaseDate = releaseDate;
        Genre = genre;
        DurationMinutes = durationMinutes;
        AgeRating = ageRating;
    }

    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int AgeRating { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Genre { get; set; }
    public int DurationMinutes { get; set; }
}