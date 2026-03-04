using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;
using System.Collections.ObjectModel;
using LibraryApp.Views;

namespace LibraryApp;

public partial class MainPage : ContentPage
{
    private AppDbContext _dbContext;
    private ObservableCollection<Book> _books = new();
    private List<Author> _authors = new();
    private List<Genre> _genres = new();
    private Book? _selectedBook;

    public MainPage()
    {
        InitializeComponent();
        _dbContext = new AppDbContext();
        
        LoadDataAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        _dbContext.Database.EnsureCreated();

        
        if (!_dbContext.Authors.Any())
        {
            _dbContext.Authors.AddRange(
                new Author { FirstName = "Лев", LastName = "Толстой", BirthDate = new DateTime(1828, 9, 9), Country = "Россия" },
                new Author { FirstName = "Фёдор", LastName = "Достоевский", BirthDate = new DateTime(1821, 11, 11), Country = "Россия" },
                new Author { FirstName = "Антон", LastName = "Чехов", BirthDate = new DateTime(1860, 1, 29), Country = "Россия" }
            );
            await _dbContext.SaveChangesAsync();
        }

        
        if (!_dbContext.Genres.Any())
        {
            _dbContext.Genres.AddRange(
                new Genre { Name = "Роман", Description = "Крупное эпическое произведение" },
                new Genre { Name = "Поэзия", Description = "Стихотворения" },
                new Genre { Name = "Драма", Description = "Пьесы" }
            );
            await _dbContext.SaveChangesAsync();
        }

        
        _authors = await _dbContext.Authors.ToListAsync();
        _genres = await _dbContext.Genres.ToListAsync();

        var books = await _dbContext.Books
            .Include(b => b.Authors)
            .Include(b => b.Genres)
            .ToListAsync();
        _books = new ObservableCollection<Book>(books);
        BooksCollectionView.ItemsSource = _books;

        // Заполнение фильтров
        GenreFilter.ItemsSource = _genres.Select(g => g.Name).Prepend("Все").ToList();
        AuthorFilter.ItemsSource = _authors.Select(a => a.FullName).Prepend("Все").ToList();
    }

    private void OnFilterChanged(object sender, EventArgs e) => ApplyFilters();
    private void OnSearchTextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();

    private void OnResetFilter(object sender, EventArgs e)
    {
        GenreFilter.SelectedIndex = 0;
        AuthorFilter.SelectedIndex = 0;
        SearchEntry.Text = string.Empty;
        ApplyFilters();
    }

    private async void ApplyFilters()
    {
        var query = _dbContext.Books
            .Include(b => b.Authors)
            .Include(b => b.Genres)
            .AsQueryable();

        if (GenreFilter.SelectedIndex > 0)
        {
            var selectedGenre = _genres[GenreFilter.SelectedIndex - 1];
            query = query.Where(b => b.Genres.Any(g => g.Id == selectedGenre.Id));
        }

        if (AuthorFilter.SelectedIndex > 0)
        {
            var selectedAuthor = _authors[AuthorFilter.SelectedIndex - 1];
            query = query.Where(b => b.Authors.Any(a => a.Id == selectedAuthor.Id));
        }

        if (!string.IsNullOrWhiteSpace(SearchEntry.Text))
        {
            var searchText = SearchEntry.Text.ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(searchText));
        }

        var filtered = await query.ToListAsync();
        _books = new ObservableCollection<Book>(filtered);
        BooksCollectionView.ItemsSource = _books;
    }

    private void OnBookSelected(object sender, SelectionChangedEventArgs e)
    {
        _selectedBook = e.CurrentSelection.FirstOrDefault() as Book;
    }

    private async void OnAddBook(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BookEditPage(_dbContext, _authors, _genres));
    }

    private async void OnEditBook(object sender, EventArgs e)
    {
        if (_selectedBook == null)
        {
            await DisplayAlert("Ошибка", "Выберите книгу для редактирования", "OK");
            return;
        }
        await Navigation.PushAsync(new BookEditPage(_dbContext, _authors, _genres, _selectedBook));
    }

    private async void OnDeleteBook(object sender, EventArgs e)
    {
        if (_selectedBook == null) return;
        bool confirm = await DisplayAlert("Подтверждение", $"Удалить книгу '{_selectedBook.Title}'?", "Да", "Нет");
        if (!confirm) return;

        _dbContext.Books.Remove(_selectedBook);
        await _dbContext.SaveChangesAsync();
        _books.Remove(_selectedBook);
        _selectedBook = null;
    }

    private async void OnManageAuthors(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AuthorsPage(_dbContext));
    }

    private async void OnManageGenres(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GenresPage(_dbContext));
    }
}