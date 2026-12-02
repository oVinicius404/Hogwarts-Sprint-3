using System.ComponentModel.DataAnnotations;

namespace Hogwarts_Academico.DTOs
{
    public class ProfessorDTO
    {
        [Required(ErrorMessage = "O nome do bruxo é obrigatório.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A casa de Hogwarts é obrigatória.")]
        public string Casa { get; set; } = string.Empty;

        [Required(ErrorMessage = "A matéria é obrigatória.")]
        public string Materia { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 999999.99, ErrorMessage = "O salário deve ser maior que zero.")]
        public decimal Salario { get; set; }
    }
}