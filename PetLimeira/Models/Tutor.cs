using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PetLimeira.Models
{
    [Table("tutor")]
    public class Tutor
    {
        // Essential data
        [Key] [Column("id_tutor")] public int IdTutor { get; private set; }
        [Column("nome_completo")] public string NameTutor { get; set; }
        [Column("cpf")] public string Cpf {  get; set; }
        [Column("criado_em")] public DateTime CreatedDate { get; init; }

        // Address
        [Column("cep")] public string Cep {  get; set; }
        [Column("rua")] public string Street { get; set; }
        [Column("cidade")] public string City { get; set; }
        [Column("numero_casa")] public string HouseNum { get; set; }
        [Column("bairro")] public string Neighborhood { get; set; }

        // Contacts
        [Column("email")] public string Email { get; set; }
        [Column("telefone1")] public string Phone1 { get; set; }
        [Column("telefone2")] public string? Phone2 { get; set; }
    }
}
