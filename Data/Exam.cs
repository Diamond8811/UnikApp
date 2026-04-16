using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnikApp.Data;
[Table("Exam")]
public partial class Exam
{
    [Column("Date")]
    public DateTime Date { get; set; }

    [Column("DisciplineCode")]
    public int DisciplineCode { get; set; }

    [Column("StudentRegNumber")]
    public int StudentRegNumber { get; set; }

    [Column("TeacherId")]
    public int TeacherId { get; set; }

    [Column("Room")]
    public string? Room { get; set; }

    [Column("Grade")]
    public int? Grade { get; set; }

    [ForeignKey(nameof(DisciplineCode))]
    public virtual Discipline DisciplineCodeNavigation { get; set; } = null!;

    [ForeignKey(nameof(StudentRegNumber))]
    public virtual Student StudentRegNumberNavigation { get; set; } = null!;

    [ForeignKey(nameof(TeacherId))]
    public virtual Teacher Teacher { get; set; } = null!;
}
