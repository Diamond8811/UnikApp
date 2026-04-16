using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UnikApp.Data;

namespace UnikApp.Services
{
    public class DatabaseService
    {
        private readonly AppDbContext _context;

        public DatabaseService()
        {
            _context = new AppDbContext();
        }

        public List<Faculty> GetFaculties(string? search = null, bool ascending = true)
        {
            var query = _context.Faculties.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(f => f.Name.Contains(search) || f.Abbreviation.Contains(search));

            query = ascending ? query.OrderBy(f => f.Name) : query.OrderByDescending(f => f.Name);

            return query.ToList();
        }

        public void AddFaculty(Faculty faculty)
        {
            _context.Faculties.Add(faculty);
            _context.SaveChanges();
        }

        public void UpdateFaculty(Faculty faculty)
        {
            _context.Entry(faculty).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteFaculty(string abbreviation)
        {
            var faculty = _context.Faculties.Find(abbreviation);
            if (faculty != null)
            {
                _context.Faculties.Remove(faculty);
                _context.SaveChanges();
            }
        }

        public List<Department> GetDepartments(string? search = null, bool ascending = true)
        {
            var query = _context.Departments.Include(d => d.Faculty).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(d => d.Name.Contains(search) || d.Code.Contains(search));

            query = ascending ? query.OrderBy(d => d.Name) : query.OrderByDescending(d => d.Name);

            return query.ToList();
        }

        public void AddDepartment(Department department)
        {
            var faculty = _context.Faculties.Find(department.FacultyAbbreviation);
            if (faculty == null)
            {
                throw new Exception($"Факультет с аббревиатурой '{department.FacultyAbbreviation}' не найден");
            }

            _context.Departments.Add(department);
            _context.SaveChanges();
        }

        public void UpdateDepartment(Department department)
        {
            _context.Entry(department).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteDepartment(string code)
        {
            var department = _context.Departments.Find(code);
            if (department != null)
            {
                _context.Departments.Remove(department);
                _context.SaveChanges();
            }
        }

        public List<Discipline> GetDisciplines(string? search = null, bool ascending = true)
        {
            var query = _context.Disciplines.Include(d => d.ExecutorDepartmentCodeNavigation).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(d => d.Name.Contains(search) || d.Code.ToString().Contains(search));

            query = ascending ? query.OrderBy(d => d.Name) : query.OrderByDescending(d => d.Name);

            return query.ToList();
        }

        public void AddDiscipline(Discipline discipline)
        {
            _context.Disciplines.Add(discipline);
            _context.SaveChanges();
        }

        public void UpdateDiscipline(Discipline discipline)
        {
            _context.Entry(discipline).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteDiscipline(int code)
        {
            var discipline = _context.Disciplines.Find(code);
            if (discipline != null)
            {
                _context.Disciplines.Remove(discipline);
                _context.SaveChanges();
            }
        }

        public List<Employee> GetEmployees(string? search = null, bool ascending = true)
        {
            var query = _context.Employees
                .Include(e => e.DepartmentCodeNavigation)
                .Include(e => e.Teacher)
                .Include(e => e.HeadOfDepartment)
                .Include(e => e.Engineer)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.LastName.Contains(search) || e.Position.Contains(search));

            query = ascending ? query.OrderBy(e => e.LastName) : query.OrderByDescending(e => e.LastName);

            return query.ToList();
        }

        public Employee GetEmployeeById(int id)
        {
            return _context.Employees
                .Include(e => e.DepartmentCodeNavigation)
                .Include(e => e.Teacher)
                .Include(e => e.HeadOfDepartment)
                .Include(e => e.Engineer)
                .FirstOrDefault(e => e.Id == id);
        }

        public void AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void UpdateEmployee(Employee employee)
        {
            _context.Entry(employee).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
        }

        public List<Student> GetStudents(string? search = null, bool ascending = true)
        {
            var query = _context.Students.Include(s => s.SpecialtyNumberNavigation).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(s => s.LastName.Contains(search));

            query = ascending ? query.OrderBy(s => s.LastName) : query.OrderByDescending(s => s.LastName);

            return query.ToList();
        }

        public void AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void UpdateStudent(Student student)
        {
            _context.Entry(student).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteStudent(int regNumber)
        {
            var student = _context.Students.Find(regNumber);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }

        public List<Exam> GetExams(string? search = null, bool ascending = true)
        {
            var query = _context.Exams
                .Include(e => e.DisciplineCodeNavigation)
                .Include(e => e.StudentRegNumberNavigation)
                .Include(e => e.Teacher)
                .ThenInclude(t => t.Employee)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.Room.Contains(search) || e.Grade.ToString().Contains(search));

            query = ascending ? query.OrderBy(e => e.Date) : query.OrderByDescending(e => e.Date);

            return query.ToList();
        }

        public void AddExam(Exam exam)
        {
            _context.Exams.Add(exam);
            _context.SaveChanges();
        }

        public void UpdateExam(Exam exam)
        {
            _context.Entry(exam).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteExam(DateTime date, int disciplineCode, int studentRegNumber)
        {
            var exam = _context.Exams.Find(date, disciplineCode, studentRegNumber);
            if (exam != null)
            {
                _context.Exams.Remove(exam);
                _context.SaveChanges();
            }
        }

        public List<Specialty> GetSpecialties(string? search = null, bool ascending = true)
        {
            var query = _context.Specialties.Include(s => s.DepartmentCodeNavigation).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(s => s.Direction.Contains(search) || s.Number.Contains(search));

            query = ascending ? query.OrderBy(s => s.Direction) : query.OrderByDescending(s => s.Direction);

            return query.ToList();
        }

        public void AddSpecialty(Specialty specialty)
        {
            _context.Specialties.Add(specialty);
            _context.SaveChanges();
        }

        public void UpdateSpecialty(Specialty specialty)
        {
            _context.Entry(specialty).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteSpecialty(string number)
        {
            var specialty = _context.Specialties.Find(number);
            if (specialty != null)
            {
                _context.Specialties.Remove(specialty);
                _context.SaveChanges();
            }
        }

        public List<Department> GetDepartmentsForCombo()
        {
            return _context.Departments.ToList();
        }

        public List<Faculty> GetFacultiesForCombo()
        {
            return _context.Faculties.ToList();
        }

        public List<Specialty> GetSpecialtiesForCombo()
        {
            return _context.Specialties.ToList();
        }

        public List<Discipline> GetDisciplinesForCombo()
        {
            return _context.Disciplines.ToList();
        }

        public List<Teacher> GetTeachersForCombo()
        {
            return _context.Teachers.Include(t => t.Employee).ToList();
        }

        public List<Student> GetStudentsForCombo()
        {
            return _context.Students.ToList();
        }

        public void AddHeadOfDepartment(HeadOfDepartment head)
        {
            _context.HeadOfDepartments.Add(head);
            _context.SaveChanges();
        }

        public void UpdateHeadOfDepartment(HeadOfDepartment head)
        {
            _context.Entry(head).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void AddTeacher(Teacher teacher)
        {
            _context.Teachers.Add(teacher);
            _context.SaveChanges();
        }

        public void UpdateTeacher(Teacher teacher)
        {
            _context.Entry(teacher).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void AddEngineer(Engineer engineer)
        {
            _context.Engineers.Add(engineer);
            _context.SaveChanges();
        }

        public void UpdateEngineer(Engineer engineer)
        {
            _context.Entry(engineer).State = EntityState.Modified;
            _context.SaveChanges();
        }

    }
}
