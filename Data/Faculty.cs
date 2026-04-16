using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnikApp.Data;
[Table("Faculty")]
public partial class Faculty
{
    [Key]
    [Column("Abbreviation")]
    public string Abbreviation { get; set; } = null!;

    [Column("Name")]
    public string Name { get; set; } = null!;

    [InverseProperty("Faculty")]
    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
}
