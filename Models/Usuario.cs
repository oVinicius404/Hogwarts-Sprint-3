using System.ComponentModel.DataAnnotations;

namespace Hogwarts_Academico.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NomeDeUsuario { get; set; } = string.Empty;

        [Required]
        public string Senha { get; set; } = string.Empty;

        [Required]
        public string Cargo { get; set; } = "Admin"; 
    }
}   