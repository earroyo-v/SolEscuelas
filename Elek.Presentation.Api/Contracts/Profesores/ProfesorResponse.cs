using Elek.Application.Services.Escuelas.DTO;
using Elek.Application.Services.Profesores.DTO;

namespace Elek.Presentation.Api.Contracts.Profesores
{
    public class ProfesorResponse
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public Guid UuidProfesor { get; set; }
        public string NombreEscuela { get; set; } = string.Empty;
        public Guid UuidEscuela { get; set; }

        public static implicit operator ProfesorResponse(ProfesorDTO profesor)
        {
            return new ProfesorResponse
            {
                Nombre = profesor.Nombre,
                Apellido = profesor.Apellido,
                UuidProfesor = profesor.Uuid,
                NombreEscuela = profesor.escuela?.Nombre ?? string.Empty,
                UuidEscuela = profesor.escuela?.UUID ?? Guid.Empty
            };
        }
    }
}
