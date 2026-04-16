using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnikApp.Data;
[Table("Engineer")]
public partial class Engineer
{
    [Key]
    [Column("EmployeeId")]
    public int EmployeeId { get; set; }

    [Column("Specialization")]
    public string Specialization { get; set; } = null!;

    [ForeignKey(nameof(EmployeeId))]
    public virtual Employee Employee { get; set; } = null!;
}
