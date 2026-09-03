using System.ComponentModel.DataAnnotations;
namespace NewtonsBiograf.API.DTOs;

public class AuditoriumDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Range (1, 1000)]
    public int Capacity { get; set; }
    public List<SeatDto> Seats { get; set; } = new ();
}

public class SeatDto
{
    [Range(1, int.MaxValue)]
    public int RowNumber { get; set; }

    [Range(1, int.MaxValue)]
    public int SeatNumber { get; set; }

    [Required]

    public string Type { get; set; } = string.Empty;
}