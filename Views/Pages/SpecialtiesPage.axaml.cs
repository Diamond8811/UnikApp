using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using UnikApp.Data;
using UnikApp.Services;

namespace UnikApp;

public partial class SpecialtiesPage : UserControl
{
    private readonly DatabaseService _dbService;
    private List<Specialty> _specialties;
    private bool _isAscending = true;
    public SpecialtiesPage(DatabaseService dbService)
    {
        InitializeComponent();
        _dbService = dbService;

        LoadData();

        SearchButton.Click += OnSearchClick;
        SortAscButton.Click += OnSortAscClick;
        SortDescButton.Click += OnSortDescClick;
        AddButton.Click += OnAddClick;
        EditButton.Click += OnEditClick;
        DeleteButton.Click += OnDeleteClick;

        SearchBox.KeyDown += (s, e) => { if (e.Key == Avalonia.Input.Key.Enter) LoadData(); };
    }

    private void LoadData()
    {
        var searchText = SearchBox?.Text;
        _specialties = _dbService.GetSpecialties(searchText, _isAscending);
        SpecialtiesGrid.ItemsSource = _specialties;
    }

    private void OnSearchClick(object? sender, RoutedEventArgs e) => LoadData();
    private void OnSortAscClick(object? sender, RoutedEventArgs e) { _isAscending = true; LoadData(); }
    private void OnSortDescClick(object? sender, RoutedEventArgs e) { _isAscending = false; LoadData(); }

    private async void OnAddClick(object? sender, RoutedEventArgs e)
    {
        var dialog = new SpecialtyDialog(_dbService);
        var result = await dialog.ShowDialog<bool?>((Window)this.VisualRoot);
        if (result == true) LoadData();
    }

    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        var selected = SpecialtiesGrid.SelectedItem as Specialty;
        if (selected == null)
        {
            await ShowMessage("Ошибка", "Выберите запись для редактирования");
            return;
        }

        var dialog = new SpecialtyDialog(_dbService, selected);
        var result = await dialog.ShowDialog<bool?>((Window)this.VisualRoot);
        if (result == true) LoadData();
    }

    private async void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        var selected = SpecialtiesGrid.SelectedItem as Specialty;
        if (selected == null)
        {
            await ShowMessage("Ошибка", "Выберите запись для удаления");
            return;
        }

        var confirm = new ConfirmDialog($"Удалить специальность '{selected.Direction}'?\nВсе связанные данные также будут удалены!");
        var result = await confirm.ShowDialog<bool?>((Window)this.VisualRoot);

        if (result == true)
        {
            try
            {
                _dbService.DeleteSpecialty(selected.Number);
                LoadData();
                await ShowMessage("Успех", "Запись удалена");
            }
            catch (System.Exception ex)
            {
                await ShowMessage("Ошибка", $"Не удалось удалить: {ex.Message}");
            }
        }
    }

    private async Task ShowMessage(string title, string message)
    {
        var msgBox = new MessageBox(title, message);
        await msgBox.ShowDialog((Window)this.VisualRoot);
    }
}