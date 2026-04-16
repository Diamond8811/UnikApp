using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace UnikApp;

public partial class ConfirmDialog : Window
{
    public ConfirmDialog(string message)
    {
        InitializeComponent();
        MessageText.Text = message;
        YesButton.Click += (s, e) => Close(true);
        NoButton.Click += (s, e) => Close(false);
    }
}