using System.ComponentModel.DataAnnotations;

namespace FilmDiary.Data.Models;

public class Movie
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = null!;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = null!;

    public int MovieGenreId { get; set; }

    public MovieGenre MovieGenre { get; set; } = null!;

    public ICollection<MovieReview> Reviews { get; set; } = new List<MovieReview>();
}
