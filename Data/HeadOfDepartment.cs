using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnikApp.Data;
[Table("HeadOfDepartment")]
public partial class HeadOfDepartment
{
    [Key]
    [Column("EmployeeId")]
    public int EmployeeId { get; set; }

    [Column("Experience")]
    public int Experience { get; set; }

    [ForeignKey(nameof(EmployeeId))]
    public virtual Employee Employee { get; set; } = null!;
}
