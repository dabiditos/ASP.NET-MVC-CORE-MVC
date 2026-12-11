using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
    public class Service
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O serviço é obrigatório.")]
        [StringLength(100, MinimumLength = 3)]
        public string Serviço { get; set; } = string.Empty;

        [Range(1, 100000, ErrorMessage = "O valor por hora deve ser um valor positivo.")]
        public decimal ValorHora { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Data de Admissão")]
        public bool Activo { get; set; } = true;
    }
}