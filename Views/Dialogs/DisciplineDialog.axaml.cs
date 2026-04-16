using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using UnikApp.Data;
using UnikApp.Services;

namespace UnikApp;

public partial class DisciplineDialog : Window
{
    private readonly DatabaseService _dbService;
    private readonly Discipline? _editingDiscipline;
    private bool _isEditMode;
    private List<Department> _departments;
    public DisciplineDialog(DatabaseService dbService, Discipline? discipline = null)
    {
        InitializeComponent();

        _dbService = dbService;
        _editingDiscipline = discipline;
        _isEditMode = discipline != null;

        LoadDepartments();

        if (_isEditMode)
        {
            Title = "Редактирование дисциплины";
            CodeBox.Text = discipline.Code.ToString();
            NameBox.Text = discipline.Name;
            HoursBox.Text = discipline.Hours.ToString();
            SelectDepartmentInCombo(discipline.ExecutorDepartmentCode);
            CodeBox.IsEnabled = false;
        }
        else
        {
            Title = "Добавление дисциплины";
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
        if (string.IsNullOrWhiteSpace(CodeBox.Text) ||
            string.IsNullOrWhiteSpace(NameBox.Text) ||
            string.IsNullOrWhiteSpace(HoursBox.Text) ||
            DepartmentCombo.SelectedItem == null)
        {
            ShowError("Заполните все поля");
            return;
        }

        if (!int.TryParse(CodeBox.Text, out int code))
        {
            ShowError("Код должен быть числом");
            return;
        }

        if (!int.TryParse(HoursBox.Text, out int hours) || hours <= 0)
        {
            ShowError("Часы должны быть положительным числом");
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
                _editingDiscipline!.Name = NameBox.Text;
                _editingDiscipline.Hours = hours;
                _editingDiscipline.ExecutorDepartmentCode = selectedDepartmentCode;
                _dbService.UpdateDiscipline(_editingDiscipline);
            }
            else
            {
                var newDiscipline = new Discipline
                {
                    Code = code,
                    Name = NameBox.Text,
                    Hours = hours,
                    ExecutorDepartmentCode = selectedDepartmentCode
                };
                _dbService.AddDiscipline(newDiscipline);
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