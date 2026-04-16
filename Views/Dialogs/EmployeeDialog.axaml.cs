using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using UnikApp.Data;
using UnikApp.Services;

namespace UnikApp;

public partial class EmployeeDialog : Window
{
    private readonly DatabaseService _dbService;
    private readonly Employee? _editingEmployee;
    private bool _isEditMode;
    private List<Department> _departments;
    private List<Employee> _employees;
    public EmployeeDialog(DatabaseService dbService, Employee? employee = null)
    {
        InitializeComponent();
        _dbService = dbService;
        _editingEmployee = employee;
        _isEditMode = employee != null;

        LoadData();

        if (_isEditMode)
        {
            Title = "Редактирование сотрудника";
            IdBox.Text = employee.Id.ToString();
            LastNameBox.Text = employee.LastName;
            SelectPosition(employee.Position);
            SalaryBox.Text = employee.Salary?.ToString();
            SelectDepartment(employee.DepartmentCode);
            SelectChief(employee.ChiefId);

            if (employee.HeadOfDepartment != null)
                ExperienceBox.Text = employee.HeadOfDepartment.Experience.ToString();
            if (employee.Teacher != null)
            {
                SelectTitle(employee.Teacher.Title);
                SelectDegree(employee.Teacher.Degree);
            }
            if (employee.Engineer != null)
                SpecializationBox.Text = employee.Engineer.Specialization;

            IdBox.IsEnabled = false;
        }
        else
        {
            Title = "Добавление сотрудника";
        }

        // Устанавливаем начальную видимость блоков
        UpdateBordersVisibility();

        PositionCombo.SelectionChanged += (s, e) => UpdateBordersVisibility();
        SaveButton.Click += OnSaveClick;
        CancelButton.Click += (s, e) => Close(false);
    }

    private void LoadData()
    {
        _departments = _dbService.GetDepartmentsForCombo();
        DepartmentCombo.ItemsSource = _departments;

        _employees = _dbService.GetEmployees();
        ChiefCombo.ItemsSource = _employees;
    }

    private void SelectPosition(string? position)
    {
        for (int i = 0; i < PositionCombo.Items.Count; i++)
        {
            var item = PositionCombo.Items[i] as ComboBoxItem;
            if (item != null && item.Content?.ToString() == position)
            {
                PositionCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private void SelectDepartment(string? departmentCode)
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

    private void SelectChief(int? chiefId)
    {
        if (chiefId == null) return;

        for (int i = 0; i < _employees.Count; i++)
        {
            if (_employees[i].Id == chiefId)
            {
                ChiefCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private void SelectTitle(string? title)
    {
        if (string.IsNullOrEmpty(title)) return;

        for (int i = 0; i < TitleCombo.Items.Count; i++)
        {
            var item = TitleCombo.Items[i] as ComboBoxItem;
            if (item != null && item.Content?.ToString() == title)
            {
                TitleCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private void SelectDegree(string? degree)
    {
        if (string.IsNullOrEmpty(degree)) return;

        for (int i = 0; i < DegreeCombo.Items.Count; i++)
        {
            var item = DegreeCombo.Items[i] as ComboBoxItem;
            if (item != null && item.Content?.ToString() == degree)
            {
                DegreeCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private void UpdateBordersVisibility()
    {
        var selected = PositionCombo.SelectedItem as ComboBoxItem;
        bool isHead = selected?.Content?.ToString() == "зав. кафедрой";
        bool isTeacher = selected?.Content?.ToString() == "преподаватель";
        bool isEngineer = selected?.Content?.ToString() == "инженер";

        HeadBorder.IsVisible = isHead;
        TeacherBorder.IsVisible = isTeacher;
        EngineerBorder.IsVisible = isEngineer;
    }

    private string? GetSelectedPosition()
    {
        var selected = PositionCombo.SelectedItem as ComboBoxItem;
        return selected?.Content?.ToString();
    }

    private string? GetSelectedDepartmentCode()
    {
        var selected = DepartmentCombo.SelectedItem as Department;
        return selected?.Code;
    }

    private int? GetSelectedChiefId()
    {
        var selected = ChiefCombo.SelectedItem as Employee;
        return selected?.Id;
    }

    private string? GetSelectedTitle()
    {
        var selected = TitleCombo.SelectedItem as ComboBoxItem;
        return selected?.Content?.ToString();
    }

    private string? GetSelectedDegree()
    {
        var selected = DegreeCombo.SelectedItem as ComboBoxItem;
        return selected?.Content?.ToString();
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(IdBox.Text) ||
            string.IsNullOrWhiteSpace(LastNameBox.Text) ||
            PositionCombo.SelectedItem == null ||
            DepartmentCombo.SelectedItem == null)
        {
            ShowError("Заполните обязательные поля");
            return;
        }

        if (!int.TryParse(IdBox.Text, out int id))
        {
            ShowError("Табельный номер должен быть числом");
            return;
        }

        decimal? salary = null;
        if (!string.IsNullOrWhiteSpace(SalaryBox.Text))
        {
            if (!decimal.TryParse(SalaryBox.Text, out decimal sal))
            {
                ShowError("Зарплата должна быть числом");
                return;
            }
            salary = sal;
        }

        var position = GetSelectedPosition();
        var departmentCode = GetSelectedDepartmentCode();
        var chiefId = GetSelectedChiefId();

        if (position == null || departmentCode == null)
        {
            ShowError("Некорректные данные");
            return;
        }

        try
        {
            if (_isEditMode)
            {
                _editingEmployee!.LastName = LastNameBox.Text;
                _editingEmployee.Position = position;
                _editingEmployee.Salary = salary;
                _editingEmployee.DepartmentCode = departmentCode;
                _editingEmployee.ChiefId = chiefId;
                _dbService.UpdateEmployee(_editingEmployee);

                UpdateRelatedData(id, position);
            }
            else
            {
                var newEmployee = new Employee
                {
                    Id = id,
                    LastName = LastNameBox.Text,
                    Position = position,
                    Salary = salary,
                    DepartmentCode = departmentCode,
                    ChiefId = chiefId
                };
                _dbService.AddEmployee(newEmployee);

                AddRelatedData(id, position);
            }

            Close(true);
        }
        catch (Exception ex)
        {
            ShowError($"Ошибка: {ex.Message}");
        }
    }

    private void AddRelatedData(int employeeId, string position)
    {
        if (position == "зав. кафедрой")
        {
            if (int.TryParse(ExperienceBox.Text, out int exp))
            {
                var head = new HeadOfDepartment
                {
                    EmployeeId = employeeId,
                    Experience = exp
                };
                _dbService.AddHeadOfDepartment(head);
            }
        }
        else if (position == "преподаватель")
        {
            var title = GetSelectedTitle();
            var degree = GetSelectedDegree();

            var teacher = new Teacher
            {
                EmployeeId = employeeId,
                Title = title,
                Degree = degree
            };
            _dbService.AddTeacher(teacher);
        }
        else if (position == "инженер")
        {
            if (!string.IsNullOrWhiteSpace(SpecializationBox.Text))
            {
                var engineer = new Engineer
                {
                    EmployeeId = employeeId,
                    Specialization = SpecializationBox.Text
                };
                _dbService.AddEngineer(engineer);
            }
        }
    }

    private void UpdateRelatedData(int employeeId, string position)
    {
        var employee = _dbService.GetEmployeeById(employeeId);
        if (employee == null) return;

        if (position == "зав. кафедрой")
        {
            if (int.TryParse(ExperienceBox.Text, out int exp))
            {
                if (employee.HeadOfDepartment != null)
                {
                    employee.HeadOfDepartment.Experience = exp;
                    _dbService.UpdateHeadOfDepartment(employee.HeadOfDepartment);
                }
                else
                {
                    var head = new HeadOfDepartment { EmployeeId = employeeId, Experience = exp };
                    _dbService.AddHeadOfDepartment(head);
                }
            }
        }
        else if (position == "преподаватель")
        {
            var title = GetSelectedTitle();
            var degree = GetSelectedDegree();

            if (employee.Teacher != null)
            {
                employee.Teacher.Title = title;
                employee.Teacher.Degree = degree;
                _dbService.UpdateTeacher(employee.Teacher);
            }
            else
            {
                var teacher = new Teacher { EmployeeId = employeeId, Title = title, Degree = degree };
                _dbService.AddTeacher(teacher);
            }
        }
        else if (position == "инженер")
        {
            if (!string.IsNullOrWhiteSpace(SpecializationBox.Text))
            {
                if (employee.Engineer != null)
                {
                    employee.Engineer.Specialization = SpecializationBox.Text;
                    _dbService.UpdateEngineer(employee.Engineer);
                }
                else
                {
                    var engineer = new Engineer { EmployeeId = employeeId, Specialization = SpecializationBox.Text };
                    _dbService.AddEngineer(engineer);
                }
            }
        }
    }

    private async void ShowError(string message)
    {
        var msgBox = new MessageBox("Ошибка", message);
        await msgBox.ShowDialog(this);
    }
}