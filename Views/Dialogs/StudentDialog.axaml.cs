using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using UnikApp.Data;
using UnikApp.Services;

namespace UnikApp;

public partial class StudentDialog : Window
{
    private readonly DatabaseService _dbService;
    private readonly Student? _editingStudent;
    private bool _isEditMode;
    private List<Specialty> _specialties;
    public StudentDialog(DatabaseService dbService, Student? student = null)
    {
        InitializeComponent();
        _dbService = dbService;
        _editingStudent = student;
        _isEditMode = student != null;

        LoadSpecialties();

        if (_isEditMode)
        {
            Title = "Редактирование студента";
            RegNumberBox.Text = student.RegNumber.ToString();
            LastNameBox.Text = student.LastName;
            SelectSpecialtyInCombo(student.SpecialtyNumber);
            RegNumberBox.IsEnabled = false;
        }
        else
        {
            Title = "Добавление студента";
        }

        SaveButton.Click += OnSaveClick;
        CancelButton.Click += (s, e) => Close(false);
    }

    private void LoadSpecialties()
    {
        _specialties = _dbService.GetSpecialtiesForCombo();
        SpecialtyCombo.ItemsSource = _specialties;
    }

    private void SelectSpecialtyInCombo(string? specialtyNumber)
    {
        if (string.IsNullOrEmpty(specialtyNumber)) return;

        for (int i = 0; i < _specialties.Count; i++)
        {
            if (_specialties[i].Number == specialtyNumber)
            {
                SpecialtyCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private string? GetSelectedSpecialtyNumber()
    {
        var selected = SpecialtyCombo.SelectedItem as Specialty;
        return selected?.Number;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(RegNumberBox.Text) ||
            string.IsNullOrWhiteSpace(LastNameBox.Text) ||
            SpecialtyCombo.SelectedItem == null)
        {
            ShowError("Заполните все поля");
            return;
        }

        if (!int.TryParse(RegNumberBox.Text, out int regNumber))
        {
            ShowError("Регистрационный номер должен быть числом");
            return;
        }

        var selectedSpecialtyNumber = GetSelectedSpecialtyNumber();
        if (selectedSpecialtyNumber == null)
        {
            ShowError("Выберите специальность");
            return;
        }

        try
        {
            if (_isEditMode)
            {
                _editingStudent!.LastName = LastNameBox.Text;
                _editingStudent.SpecialtyNumber = selectedSpecialtyNumber;
                _dbService.UpdateStudent(_editingStudent);
            }
            else
            {
                var newStudent = new Student
                {
                    RegNumber = regNumber,
                    LastName = LastNameBox.Text,
                    SpecialtyNumber = selectedSpecialtyNumber
                };
                _dbService.AddStudent(newStudent);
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