using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Desafio2DES2025.Entities.DTO
{
    public class InstructorDto
    {
        public int Codigo { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string NombreInstructor { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especialidad es requerida")]
        public string Especialidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Formato de email invalido")]
        public string Email { get; set; } = string.Empty;
    }
}