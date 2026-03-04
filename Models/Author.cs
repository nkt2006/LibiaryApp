using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models;

public class Author
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    // Навигационное свойство для связи многие-ко-многим с книгами
    public ICollection<Book> Books { get; set; } = new List<Book>();

    // Вычисляемое поле для отображения полного имени
    public string FullName => $"{LastName} {FirstName}";
}