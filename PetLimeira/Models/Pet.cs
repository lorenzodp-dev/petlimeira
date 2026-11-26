using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PetLimeira.Models
{
    public enum SexoPet
    {
        M,
        F
    }

    [Table("animal")]
    public class Pet
    {
        [Key]
        [Column("id_animal")]
        public int IdAnimal { get; set; }

        [Column("id_tutor")]
        public int IdTutor { get; set; }

        [ForeignKey("IdTutor")]
        public Tutor? Tutor { get; set; }

        [Required]
        [MaxLength(80)]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(40)]
        [Column("especie")]
        public string Especie { get; set; } = string.Empty;

        [Required]
        [MaxLength(60)]
        [Column("raca")]
        public string Raca { get; set; } = string.Empty;

        [Required]
        [Column("data_nascimento", TypeName = "date")]
        public DateTime DataNascimento { get; set; }

        [Required]
        [Column("peso_kg", TypeName = "decimal(5,2)")]
        public decimal PesoKg { get; set; }

        [Required]
        [Column("castrado")]
        public bool IsCastrated { get; set; }

        [Column("sexo", TypeName = "enum('M', 'F')")]
        public SexoPet? Sexo { get; set; }
    }
}
