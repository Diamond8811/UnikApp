using Avalonia.Controls;
using UnikApp.Services;


namespace UnikApp
{
    public partial class MainWindow : Window
    {

        private readonly DatabaseService _dbService;
        private UserControl? _currentPage;

        public MainWindow()
        {
            InitializeComponent();

            _dbService = new DatabaseService();

            BtnFaculties.Click += (s, e) => NavigateTo(new FacultiesPage(_dbService));
            BtnDepartments.Click += (s, e) => NavigateTo(new DepartmentsPage(_dbService));
            BtnDisciplines.Click += (s, e) => NavigateTo(new DisciplinesPage(_dbService));
            BtnEmployees.Click += (s, e) => NavigateTo(new EmployeesPage(_dbService));
            BtnSpecialties.Click += (s, e) => NavigateTo(new SpecialtiesPage(_dbService));
            BtnStudents.Click += (s, e) => NavigateTo(new StudentsPage(_dbService));
            BtnExams.Click += (s, e) => NavigateTo(new ExamsPage(_dbService));
            BtnLogout.Click += (s, e) => Logout();

            NavigateTo(new FacultiesPage(_dbService));
        }

        private void NavigateTo(UserControl page)
        {
            _currentPage = page;
            MainContent.Content = page;
        }

        private void Logout()
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }
    }
}