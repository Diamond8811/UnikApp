using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using UnikApp.Data;
using UnikApp.Services;

namespace UnikApp;

public partial class SpecialtyDialog : Window
{
    private readonly DatabaseService _dbService;
    private readonly Specialty? _editingSpecialty;
    private bool _isEditMode;
    private List<Department> _departments;
    public SpecialtyDialog(DatabaseService dbService, Specialty? specialty = null)
    {
        InitializeComponent();
        _dbService = dbService;
        _editingSpecialty = specialty;
        _isEditMode = specialty != null;

        LoadDepartments();

        if (_isEditMode)
        {
            Title = "Редактирование специальности";
            NumberBox.Text = specialty.Number;
            DirectionBox.Text = specialty.Direction;
            SelectDepartmentInCombo(specialty.DepartmentCode);
            NumberBox.IsEnabled = false;
        }
        else
        {
            Title = "Добавление специальности";
        }

        SaveButton.Click += OnSaveClick;
        CancelButton.Click += (s, e) => Close(false);
    }

    private void LoadDepartments()
    {
        _departments = _dbService.GetDepartmentsForCombo();
        DepartmentCombo.ItemsSource = _departments;
    }

    private void SelectDepartmentInCombo(string? departmentCode)
    {
        if (string.IsNullOrEmpty(departmentCode)) return;

        for (int i = 0; i < _departments.Count; i++)
        {
            if (_departments[i].Code == departmentCode)
            {
                DepartmentCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private string? GetSelectedDepartmentCode()
    {
        var selected = DepartmentCombo.SelectedItem as Department;
        return selected?.Code;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NumberBox.Text) ||
            string.IsNullOrWhiteSpace(DirectionBox.Text) ||
            DepartmentCombo.SelectedItem == null)
        {
            ShowError("Заполните все поля");
            return;
        }

        var selectedDepartmentCode = GetSelectedDepartmentCode();
        if (selectedDepartmentCode == null)
        {
            ShowError("Выберите кафедру");
            return;
        }

        try
        {
            if (_isEditMode)
            {
                _editingSpecialty!.Direction = DirectionBox.Text;
                _editingSpecialty.DepartmentCode = selectedDepartmentCode;
                _dbService.UpdateSpecialty(_editingSpecialty);
            }
            else
            {
                var newSpecialty = new Specialty
                {
                    Number = NumberBox.Text,
                    Direction = DirectionBox.Text,
                    DepartmentCode = selectedDepartmentCode
                };
                _dbService.AddSpecialty(newSpecialty);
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