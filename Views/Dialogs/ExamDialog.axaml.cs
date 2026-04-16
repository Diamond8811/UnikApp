using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using UnikApp.Data;
using UnikApp.Services;

namespace UnikApp;

public partial class ExamDialog : Window
{
    private readonly DatabaseService _dbService;
    private readonly Exam? _editingExam;
    private bool _isEditMode;
    private List<Discipline> _disciplines;
    private List<Student> _students;
    private List<Teacher> _teachers;
    public ExamDialog(DatabaseService dbService, Exam? exam = null)
    {
        InitializeComponent();

        _dbService = dbService;
        _editingExam = exam;
        _isEditMode = exam != null;

        LoadData();

        if (_isEditMode)
        {
            Title = "Редактирование экзамена";
            DatePicker.SelectedDate = exam.Date;
            SelectDiscipline(exam.DisciplineCode);
            SelectStudent(exam.StudentRegNumber);
            SelectTeacher(exam.TeacherId );
            RoomBox.Text = exam.Room;
            SelectGrade(exam.Grade);

            DatePicker.IsEnabled = false;
            DisciplineCombo.IsEnabled = false;
            StudentCombo.IsEnabled = false;
        }
        else
        {
            Title = "Добавление экзамена";
            DatePicker.SelectedDate = DateTime.Today;
        }

        SaveButton.Click += OnSaveClick;
        CancelButton.Click += (s, e) => Close(false);
    }

    private void LoadData()
    {
        _disciplines = _dbService.GetDisciplinesForCombo();
        DisciplineCombo.ItemsSource = _disciplines;

        _students = _dbService.GetStudentsForCombo();
        StudentCombo.ItemsSource = _students;

        _teachers = _dbService.GetTeachersForCombo();
        TeacherCombo.ItemsSource = _teachers;
    }

    private void SelectDiscipline(int disciplineCode)
    {
        for (int i = 0; i < _disciplines.Count; i++)
        {
            if (_disciplines[i].Code == disciplineCode)
            {
                DisciplineCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private void SelectStudent(int studentRegNumber)
    {
        for (int i = 0; i < _students.Count; i++)
        {
            if (_students[i].RegNumber == studentRegNumber)
            {
                StudentCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private void SelectTeacher(int teacherId)
    {
        for (int i = 0; i < _teachers.Count; i++)
        {
            if (_teachers[i].EmployeeId == teacherId)
            {
                TeacherCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private void SelectGrade(int? grade)
    {
        if (grade == null) return;

        for (int i = 0; i < GradeCombo.Items.Count; i++)
        {
            var item = GradeCombo.Items[i] as ComboBoxItem;
            if (item != null && item.Content?.ToString() == grade.ToString())
            {
                GradeCombo.SelectedIndex = i;
                break;
            }
        }
    }

    private int? GetSelectedDisciplineCode()
    {
        var selected = DisciplineCombo.SelectedItem as Discipline;
        return selected?.Code;
    }

    private int? GetSelectedStudentRegNumber()
    {
        var selected = StudentCombo.SelectedItem as Student;
        return selected?.RegNumber;
    }

    private int? GetSelectedTeacherId()
    {
        var selected = TeacherCombo.SelectedItem as Teacher;
        return selected?.EmployeeId;
    }

    private int? GetSelectedGrade()
    {
        var selected = GradeCombo.SelectedItem as ComboBoxItem;
        if (selected != null && int.TryParse(selected.Content?.ToString(), out int grade))
            return grade;
        return null;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (DatePicker.SelectedDate == null ||
            DisciplineCombo.SelectedItem == null ||
            StudentCombo.SelectedItem == null ||
            TeacherCombo.SelectedItem == null ||
            GradeCombo.SelectedItem == null)
        {
            ShowError("Заполните все поля");
            return;
        }

        var date = DatePicker.SelectedDate.Value;
        var disciplineCode = GetSelectedDisciplineCode();
        var studentRegNumber = GetSelectedStudentRegNumber();
        var teacherId = GetSelectedTeacherId();
        var room = RoomBox.Text;
        var grade = GetSelectedGrade();

        if (disciplineCode == null || studentRegNumber == null || teacherId == null || grade == null)
        {
            ShowError("Некорректные данные");
            return;
        }

        try
        {
            if (_isEditMode)
            {
                _editingExam!.Room = room;
                _editingExam.Grade = grade;
                _dbService.UpdateExam(_editingExam);
            }
            else
            {
                var newExam = new Exam
                {
                    Date = (date.Date),
                    DisciplineCode = disciplineCode.Value,
                    StudentRegNumber = studentRegNumber.Value,
                    TeacherId = teacherId.Value,
                    Room = room,
                    Grade = grade
                };
                _dbService.AddExam(newExam);
            }

            Close(true);
        }
        catch (Exception ex)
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