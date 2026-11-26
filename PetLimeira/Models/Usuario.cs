using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PetLimeira.Models
{
    [Table("users")]
    public class Usuario
    {
        [Key][Column("id")] public int Id { get; set; }
        [Column("login")] public string User { get; set; } = string.Empty;
        [Column("password")] public string Password { get; set; } = string.Empty;
    }
}
