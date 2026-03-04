using LibraryApp.Models;
using LibraryApp.Data;
using System.Collections.ObjectModel;

namespace LibraryApp.Views;

public partial class BookEditPage : ContentPage
{
    private AppDbContext _dbContext;
    public Book Book { get; set; }
    public string PageTitle { get; set; }

    public ObservableCollection<SelectableItem<Author>> AllAuthors { get; set; } = new();
    public ObservableCollection<SelectableItem<Genre>> AllGenres { get; set; } = new();

    public BookEditPage(AppDbContext context, List<Author> allAuthors, List<Genre> allGenres, Book? existingBook = null)
    {
        InitializeComponent();
        _dbContext = context;

        if (existingBook != null)
        {
            Book = existingBook;
            PageTitle = "Редактирование книги";
        }
        else
        {
            Book = new Book();
            PageTitle = "Добавление книги";
        }

        // Заполняем списки выбора
        foreach (var author in allAuthors)
        {
            var isSelected = existingBook?.Authors?.Any(a => a.Id == author.Id) ?? false;
            AllAuthors.Add(new SelectableItem<Author> { Item = author, IsSelected = isSelected });
        }

        foreach (var genre in allGenres)
        {
            var isSelected = existingBook?.Genres?.Any(g => g.Id == genre.Id) ?? false;
            AllGenres.Add(new SelectableItem<Genre> { Item = genre, IsSelected = isSelected });
        }

        BindingContext = this;
    }

    private async void OnSave(object sender, EventArgs e)
    {
        try
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(Book.Title))
            {
                await DisplayAlert("Ошибка", "Введите название книги", "OK");
                return;
            }

            var selectedAuthors = AllAuthors.Where(x => x.IsSelected).Select(x => x.Item).ToList();
            if (!selectedAuthors.Any())
            {
                await DisplayAlert("Ошибка", "Выберите хотя бы одного автора", "OK");
                return;
            }

            var selectedGenres = AllGenres.Where(x => x.IsSelected).Select(x => x.Item).ToList();
            if (!selectedGenres.Any())
            {
                await DisplayAlert("Ошибка", "Выберите хотя бы один жанр", "OK");
                return;
            }

            Book.Authors = selectedAuthors;
            Book.Genres = selectedGenres;

            if (Book.Id == 0)
                _dbContext.Books.Add(Book);
            else
                _dbContext.Books.Update(Book);

            await _dbContext.SaveChangesAsync();
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            var innerMessage = ex.InnerException?.Message ?? ex.Message;
            await DisplayAlert("Ошибка БД", innerMessage, "OK");
        }
    }

    private async void OnCancel(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}