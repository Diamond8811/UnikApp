using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using UnikApp.Data;
using UnikApp.Services;

namespace UnikApp;

public partial class FacultyDialog : Window
{

    private readonly DatabaseService _dbService;
    private readonly Faculty? _editingFaculty;
    private bool _isEditMode;

    public FacultyDialog(DatabaseService dbService, Faculty? faculty = null)
    {
        InitializeComponent();

        _dbService = dbService;
        _editingFaculty = faculty;
        _isEditMode = faculty != null;

        if (_isEditMode)
        {
            Title = "Редактирование факультета";
            AbbreviationBox.Text = faculty.Abbreviation;
            NameBox.Text = faculty.Name;
            AbbreviationBox.IsEnabled = false; 
        }
        else
        {
            Title = "Добавление факультета";
        }

        SaveButton.Click += OnSaveClick;
        CancelButton.Click += (s, e) => Close(false);
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(AbbreviationBox.Text) || string.IsNullOrWhiteSpace(NameBox.Text))
        {
            ShowError("Заполните все поля");
            return;
        }

        try
        {
            if (_isEditMode)
            {
                _editingFaculty.Name = NameBox.Text;
                _dbService.UpdateFaculty(_editingFaculty);
            }
            else
            {
                var newFaculty = new Faculty
                {
                    Abbreviation = AbbreviationBox.Text,
                    Name = NameBox.Text
                };
                _dbService.AddFaculty(newFaculty);
            }

            Close(true);
        }
        catch (System.Exception ex)
        {
            ShowError($"Ошибка: {ex.Message}");
        }
    }

    private async void ShowError(string message)
    {
        var msgBox = new MessageBox("Ошибка", message);
        await msgBox.ShowDialog(this);
    }
}