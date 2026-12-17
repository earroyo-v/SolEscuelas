using Elek.Application.Services.Escuelas.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elek.Application.Services.Alumnos.DTO
{
    public class AlumnoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public DateTime FechaNacimiento { get; set; }
        //public int IdEscuela { get; set; }
        public Guid Uuid { get; set; }
        public EscuelaDTO? escuela { get; set; }
    }
}
