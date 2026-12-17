using Elek.Application.Services.Alumnos.DTO;
using Elek.Application.Services.Escuelas.DTO;
using Elek.Application.Services.Profesores.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elek.Application.Services.Alumnos.Mappers
{
    public static class AlumnoMap
    {
        public static AlumnoDTO ToDTO(this Domain.Domain.Alumno alumno)
        {
            return new AlumnoDTO
            {
                Id = alumno.Id,
                Nombre = alumno.Nombre,
                Apellido = alumno.Apellido,
                FechaNacimiento = alumno.FechaNacimiento,
                //IdEscuela = alumno.IdEscuela,
                Uuid = alumno.Uuid,
                escuela = new EscuelaDTO()
                {
                    Id = alumno.IdEscuela,
                    // Add other properties of EscuelaDTO if needed
                }
            };
        }
        public static Domain.Domain.Alumno ToDomain(this AlumnoDTO alumnoDTO)
        {
            return new Domain.Domain.Alumno(alumnoDTO.Id, alumnoDTO.Nombre, alumnoDTO.Apellido, alumnoDTO.FechaNacimiento ,alumnoDTO.escuela!.Id, alumnoDTO.Uuid);
        }
    }
}
