using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnikApp.Data;
[Table("Department")]
public partial class Department
{
    [Key]
    [Column("Code")]
    public string Code { get; set; } = null!;

    [Column("Name")]
    public string Name { get; set; } = null!;

    [Column("FacultyAbbreviation")]
    public string FacultyAbbreviation { get; set; } = null!;

    [ForeignKey(nameof(FacultyAbbreviation))]
    [InverseProperty("Departments")]
    public virtual Faculty Faculty { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public virtual ICollection<Specialty> Specialties { get; set; } = new List<Specialty>();
    public virtual ICollection<Discipline> Disciplines { get; set; } = new List<Discipline>();
}
