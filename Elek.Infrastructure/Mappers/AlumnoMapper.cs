using Elek.Application.Services.Alumnos.DTO;
using Elek.Application.Services.Escuelas.DTO;
using Elek.Application.Services.Profesores.DTO;
using Elek.Domain.Domain;
using Elek.Infrastructure.Persistence.StoredProcedures.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elek.Infrastructure.Mappers
{
    public static class AlumnoMapper
    {
        public static AlumnoDTO ToDTO(this Alumno alumno)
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
        public static Alumno ToDomain(this AlumnoDTO alumnoDTO)
        {
            return new Alumno(alumnoDTO.Id, alumnoDTO.Nombre, alumnoDTO.Apellido, alumnoDTO.FechaNacimiento, alumnoDTO.escuela!.Id, alumnoDTO.Uuid);
        }
        public static AlumnoDTO ToDTO(this AlumnoSP alumnoSP)
        {
            return new AlumnoDTO
            {
                Id = alumnoSP.Id,
                Nombre = alumnoSP.Nombre,
                Apellido = alumnoSP.Apellido,
                FechaNacimiento = alumnoSP.FechaNacimiento,
                //IdEscuela = alumnoSP.IdEscuela,
                Uuid = alumnoSP.Uuid,
                escuela = new EscuelaDTO()
                {
                    Id = alumnoSP.IdEscuela,
                    Nombre = alumnoSP.NombreEscuela,
                    UUID = alumnoSP.UuidEscuela
                } ?? new EscuelaDTO()
            };
        }
    }
}
