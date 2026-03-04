using LibraryApp.Views;

namespace LibraryApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        
        MainPage = new NavigationPage(new MainPage());
    }
}