using LibraryApp.Models;
using LibraryApp.Data;

namespace LibraryApp.Views;

public partial class AuthorEditPage : ContentPage
{
    private AppDbContext _dbContext;
    public Author Author { get; set; }
    public string PageTitle { get; set; }

    public AuthorEditPage(AppDbContext context, Author? existingAuthor = null)
    {
        InitializeComponent();
        _dbContext = context;

        if (existingAuthor != null)
        {
            Author = existingAuthor;
            PageTitle = "Редактирование автора";
        }
        else
        {
            Author = new Author();
            PageTitle = "Добавление автора";
        }

        BindingContext = this;
    }

    private async void OnSave(object sender, EventArgs e)
    {
        try
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(Author.FirstName) || string.IsNullOrWhiteSpace(Author.LastName))
            {
                await DisplayAlert("Ошибка", "Заполните имя и фамилию", "OK");
                return;
            }

            if (Author.Id == 0)
                _dbContext.Authors.Add(Author);
            else
                _dbContext.Authors.Update(Author);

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