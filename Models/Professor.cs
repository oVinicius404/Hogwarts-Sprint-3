using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hogwarts_Academico.Models
{
    public class Professor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do bruxo é obrigatório.")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A casa de Hogwarts é obrigatória.")]
        [StringLength(50)]
        public string Casa { get; set; } = string.Empty; 
        // Grifinória, Sonserina, Corvinal, Lufa-Lufa

        [Required(ErrorMessage = "A matéria lecionada é obrigatória.")]
        [StringLength(100)]
        public string Materia { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Salario { get; set; }
    }
}