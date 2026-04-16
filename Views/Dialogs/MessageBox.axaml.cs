using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace UnikApp;

public partial class MessageBox : Window
{
    public MessageBox(string title, string message)
    {
        InitializeComponent();
        TitleText.Text = title;
        MessageText.Text = message;
        OkButton.Click += (s, e) => Close(true);
    }
}