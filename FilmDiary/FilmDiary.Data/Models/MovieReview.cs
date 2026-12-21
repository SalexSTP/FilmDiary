using System.ComponentModel.DataAnnotations;

namespace FilmDiary.Data.Models;

public class MovieReview
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int MovieId { get; set; }

    public Movie Movie { get; set; } = null!;

    [Range(1, 10)]
    public int Rating { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Text { get; set; } = null!;
}
