using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;
using System.Collections.ObjectModel;

namespace LibraryApp.Views;

public partial class AuthorsPage : ContentPage
{
    private AppDbContext _dbContext;
    private ObservableCollection<Author> _authors = new();
    private Author? _selectedAuthor;

    public AuthorsPage(AppDbContext context)
    {
        InitializeComponent();
        _dbContext = context;
        LoadAuthors();
    }

    private async void LoadAuthors()
    {
        var authors = await _dbContext.Authors.ToListAsync();
        _authors = new ObservableCollection<Author>(authors);
        AuthorsCollectionView.ItemsSource = _authors;
    }

    private void OnAuthorSelected(object sender, SelectionChangedEventArgs e)
    {
        _selectedAuthor = e.CurrentSelection.FirstOrDefault() as Author;
    }

    private async void OnAddAuthor(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AuthorEditPage(_dbContext));
    }

    private async void OnEditAuthor(object sender, EventArgs e)
    {
        if (_selectedAuthor == null)
        {
            await DisplayAlert("Ошибка", "Выберите автора для редактирования", "OK");
            return;
        }
        await Navigation.PushAsync(new AuthorEditPage(_dbContext, _selectedAuthor));
    }

    private async void OnDeleteAuthor(object sender, EventArgs e)
    {
        if (_selectedAuthor == null) return;
        bool confirm = await DisplayAlert("Подтверждение", $"Удалить автора '{_selectedAuthor.FullName}'? Это также удалит все его книги.", "Да", "Нет");
        if (!confirm) return;

        _dbContext.Authors.Remove(_selectedAuthor);
        await _dbContext.SaveChangesAsync();
        _authors.Remove(_selectedAuthor);
        _selectedAuthor = null;
    }

    private async void OnBack(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}