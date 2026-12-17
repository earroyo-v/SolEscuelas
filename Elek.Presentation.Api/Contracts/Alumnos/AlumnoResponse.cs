using Elek.Application.Services.Alumnos.DTO;
using Elek.Application.Services.Profesores.DTO;
using Elek.Presentation.Api.Contracts.Profesores;

namespace Elek.Presentation.Api.Contracts.Alumnos
{
    public class AlumnoResponse
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public Guid UuidAlumno { get; set; }
        public string NombreEscuela { get; set; } = string.Empty;
        public Guid UuidEscuela { get; set; }

        public static implicit operator AlumnoResponse(AlumnoDTO alumno)
        {
            return new AlumnoResponse
            {
                Nombre = alumno.Nombre,
                Apellido = alumno.Apellido,
                FechaNacimiento = alumno.FechaNacimiento,
                UuidAlumno = alumno.Uuid,
                NombreEscuela = alumno.escuela?.Nombre ?? string.Empty,
                UuidEscuela = alumno.escuela?.UUID ?? Guid.Empty
            };
        }
    }
}
