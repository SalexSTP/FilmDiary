using System.ComponentModel.DataAnnotations;

namespace FilmDiary.Data.Models;

public class MovieGenre
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(60)]
    public string Name { get; set; } = null!;

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
