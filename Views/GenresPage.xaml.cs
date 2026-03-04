using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;
using System.Collections.ObjectModel;

namespace LibraryApp.Views;

public partial class GenresPage : ContentPage
{
    private AppDbContext _dbContext;
    private ObservableCollection<Genre> _genres = new();
    private Genre? _selectedGenre;

    public GenresPage(AppDbContext context)
    {
        InitializeComponent();
        _dbContext = context;
        LoadGenres();
    }

    private async void LoadGenres()
    {
        var genres = await _dbContext.Genres.ToListAsync();
        _genres = new ObservableCollection<Genre>(genres);
        GenresCollectionView.ItemsSource = _genres;
    }

    private void OnGenreSelected(object sender, SelectionChangedEventArgs e)
    {
        _selectedGenre = e.CurrentSelection.FirstOrDefault() as Genre;
    }

    private async void OnAddGenre(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GenreEditPage(_dbContext));
    }

    private async void OnEditGenre(object sender, EventArgs e)
    {
        if (_selectedGenre == null)
        {
            await DisplayAlert("Ошибка", "Выберите жанр для редактирования", "OK");
            return;
        }
        await Navigation.PushAsync(new GenreEditPage(_dbContext, _selectedGenre));
    }

    private async void OnDeleteGenre(object sender, EventArgs e)
    {
        if (_selectedGenre == null) return;
        bool confirm = await DisplayAlert("Подтверждение", $"Удалить жанр '{_selectedGenre.Name}'? Это также удалит все книги этого жанра.", "Да", "Нет");
        if (!confirm) return;

        _dbContext.Genres.Remove(_selectedGenre);
        await _dbContext.SaveChangesAsync();
        _genres.Remove(_selectedGenre);
        _selectedGenre = null;
    }

    private async void OnBack(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}