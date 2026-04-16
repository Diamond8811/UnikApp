using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnikApp.Data;
[Table("Discipline")]
public partial class Discipline
{
    [Key]
    [Column("Code")]
    public int Code { get; set; }

    [Column("Hours")]
    public int Hours { get; set; }

    [Column("Name")]
    public string Name { get; set; } = null!;

    [Column("ExecutorDepartmentCode")]
    public string ExecutorDepartmentCode { get; set; } = null!;

    [ForeignKey(nameof(ExecutorDepartmentCode))]
    public virtual Department ExecutorDepartmentCodeNavigation { get; set; } = null!;

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
