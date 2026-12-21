using System.ComponentModel.DataAnnotations;

namespace FilmDiary.Data.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = null!;

    [Required]
    [MaxLength(256)]
    public string PasswordHash { get; set; } = null!;

    public ICollection<MovieReview> Reviews { get; set; } = new List<MovieReview>();
}
