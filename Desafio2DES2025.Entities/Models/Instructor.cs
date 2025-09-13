using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio2DES2025.Entities.Models
{
    public class Instructor
    {
        public int IdInstructor { get; set; }
        public required string Nombre { get; set; }
        public required string Especialidad { get; set; }
        public required string Email { get; set; }
    }
}