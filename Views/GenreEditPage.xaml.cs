using LibraryApp.Models;
using LibraryApp.Data;

namespace LibraryApp.Views;

public partial class GenreEditPage : ContentPage
{
    private AppDbContext _dbContext;
    public Genre Genre { get; set; }
    public string PageTitle { get; set; }

    public GenreEditPage(AppDbContext context, Genre? existingGenre = null)
    {
        InitializeComponent();
        _dbContext = context;

        if (existingGenre != null)
        {
            Genre = existingGenre;
            PageTitle = "Редактирование жанра";
        }
        else
        {
            Genre = new Genre();
            PageTitle = "Добавление жанра";
        }

        BindingContext = this;
    }

    private async void OnSave(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Genre.Name))
            {
                await DisplayAlert("Ошибка", "Введите название жанра", "OK");
                return;
            }

            if (Genre.Id == 0)
                _dbContext.Genres.Add(Genre);
            else
                _dbContext.Genres.Update(Genre);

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