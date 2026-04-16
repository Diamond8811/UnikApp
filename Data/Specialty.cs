using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnikApp.Data;
[Table("Specialty")]
public partial class Specialty
{
    [Key]
    [Column("Number")]

    public string Number { get; set; } = null!;

    [Column("Direction")]
    public string Direction { get; set; } = null!;

    [Column("DepartmentCode")]
    public string DepartmentCode { get; set; } = null!;

    [ForeignKey(nameof(DepartmentCode))]
    public virtual Department DepartmentCodeNavigation { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
