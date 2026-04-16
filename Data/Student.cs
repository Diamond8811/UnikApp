using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnikApp.Data;
[Table("Student")]
public partial class Student
{
    [Key]
    [Column("RegNumber")]
    public int RegNumber { get; set; }

    [Column("SpecialtyNumber")]
    public string SpecialtyNumber { get; set; } = null!;

    [Column("LastName")]
    public string LastName { get; set; } = null!;

    [ForeignKey(nameof(SpecialtyNumber))]
    public virtual Specialty SpecialtyNumberNavigation { get; set; } = null!;

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
