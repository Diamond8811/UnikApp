using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnikApp.Data;
[Table("Teacher")]
public partial class Teacher
{
    [Key]
    [Column("EmployeeId")]
    public int EmployeeId { get; set; }

    [Column("Title")]
    public string? Title { get; set; }

    [Column("Degree")]
    public string? Degree { get; set; }

    [ForeignKey(nameof(EmployeeId))]
    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
