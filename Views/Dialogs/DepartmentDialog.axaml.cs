using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using UnikApp.Data;
using UnikApp.Services;

namespace UnikApp;

public partial class DepartmentDialog : Window
{
    private readonly DatabaseService _dbService;
    private readonly Department? _editingDepartment;
    private bool _isEditMode;
    private List<Faculty> _faculties;
    public DepartmentDialog(DatabaseService dbService, Department? department = null)
    {
        InitializeComponent();
        _dbService = dbService;
        _editingDepartment = department;
        _isEditMode = department != null;

        LoadFaculties();

        if (_isEditMode)
        {
            Title = "Редактирование кафедры";
            CodeBox.Text = department.Code;
            NameBox.Text = department.Name;
            
            SelectFacultyInCombo(department.FacultyAbbreviation);
            CodeBox.IsEnabled = false;
        }
        else
        {
            Title = "Добавление кафедры";
        }

        SaveButton.Click += OnSaveClick;
        CancelButton.Click += (s, e) => Close(false);
    }

    private void LoadFaculties()
    {
        _faculties = _dbService.GetFacultiesForCombo();
        FacultyCombo.ItemsSource = _faculties;
    }

    private void SelectFacultyInCombo(string? facultyAbbreviation)
    {
        if (string.IsNullOrEmpty(facultyAbbreviation)) return;

        for (int i = 0; i < _faculties.Count; i++)
        {
            if (_faculties[i].Abbreviation == facultyAbbreviation)
            {
                FacultyCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private string? GetSelectedFacultyAbbreviation()
    {
        var selected = FacultyCombo.SelectedItem as Faculty;
        return selected?.Abbreviation;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CodeBox.Text) ||
            string.IsNullOrWhiteSpace(NameBox.Text) ||
            FacultyCombo.SelectedItem == null)
        {
            ShowError("Заполните все поля");
            return;
        }

        var selectedFacultyAbbr = GetSelectedFacultyAbbreviation();
        if (selectedFacultyAbbr == null)
        {
            ShowError("Выберите факультет");
            return;
        }

        try
        {
            if (_isEditMode)
            {
                _editingDepartment!.Name = NameBox.Text;
                _editingDepartment.FacultyAbbreviation = selectedFacultyAbbr;
                _dbService.UpdateDepartment(_editingDepartment);
            }
            else
            {
                var newDepartment = new Department
                {
                    Code = CodeBox.Text,
                    Name = NameBox.Text,
                    FacultyAbbreviation = selectedFacultyAbbr
                };
                _dbService.AddDepartment(newDepartment);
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