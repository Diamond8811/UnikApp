using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnikApp.Data;
[Table("Employee")]
public partial class Employee
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    [Column("DepartmentCode")]
    public string DepartmentCode { get; set; } = null!;

    [Column("LastName")]
    public string LastName { get; set; } = null!;

    [Column("Position")]
    public string Position { get; set; } = null!;

    [Column("Salary")]
    public decimal? Salary { get; set; }

    [Column("ChiefId")]
    public int? ChiefId { get; set; }

    [ForeignKey(nameof(DepartmentCode))]
    public virtual Department DepartmentCodeNavigation { get; set; } = null!;

    [ForeignKey(nameof(ChiefId))]
    public virtual Employee? Chief { get; set; }

    public virtual ICollection<Employee> InverseChief { get; set; } = new List<Employee>();
    public virtual HeadOfDepartment? HeadOfDepartment { get; set; }
    public virtual Engineer? Engineer { get; set; }
    public virtual Teacher? Teacher { get; set; }
}
