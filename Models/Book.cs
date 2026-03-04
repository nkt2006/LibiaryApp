using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public int? PublishYear { get; set; }

    [MaxLength(13)]
    public string ISBN { get; set; } = string.Empty;

    public int? QuantityInStock { get; set; }

    // Навигационные свойства для связей многие-ко-многим
    public ICollection<Author> Authors { get; set; } = new List<Author>();
    public ICollection<Genre> Genres { get; set; } = new List<Genre>();

    
    public string AuthorsDisplay => string.Join(", ", Authors.Select(a => a.FullName));
    public string GenresDisplay => string.Join(", ", Genres.Select(g => g.Name));
}