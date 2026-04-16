using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using UnikApp.Services;

namespace UnikApp;

public partial class LoginWindow : Window
{

    private readonly DatabaseService _dbService;
    private const string CorrectPassword = "student2024";

    public LoginWindow()
    {
        InitializeComponent();
        _dbService = new DatabaseService();

        LoginButton.Click += OnLoginClick;
        PasswordBox.KeyDown += OnPasswordKeyDown;
    }

    private void OnPasswordKeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        if (e.Key == Avalonia.Input.Key.Enter)
        {
            TryLogin();
        }
    }

    private void OnLoginClick(object? sender, RoutedEventArgs e)
    {
        TryLogin();
    }

    private void TryLogin()
    {
        var password = PasswordBox.Text;

        if (password == CorrectPassword)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
        else
        {
            ErrorMessage.Text = "Неверный пароль!";
            ErrorMessage.IsVisible = true;
            PasswordBox.Text = "";
        }
    }
}