using Elek.Application.Services.Alumnos.DTO;
using Elek.Application.Services.Escuelas.DTO;
using Elek.Application.Services.Profesores.DTO;
using Elek.Presentation.Api.Contracts.Profesores;

namespace Elek.Presentation.Api.Contracts.Alumnos
{
    public class AlumnoRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public Guid UuidEscuela { get; set; }
        public static implicit operator AlumnoDTO(AlumnoRequest alumno)
        {
            return new AlumnoDTO
            {
                Nombre = alumno.Nombre,
                Apellido = alumno.Apellido,
                FechaNacimiento = alumno.FechaNacimiento,
                escuela = new EscuelaDTO { UUID = alumno.UuidEscuela }
            };
        }
    }
}
