using Elek.Application.Repositories;
using Elek.Application.Services.Alumnos.DTO;
using Elek.Application.Services.Profesores.DTO;
using Elek.Domain.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elek.Application.Services.Alumnos
{
    public class AlumnoService : IAlumnoService
    {
        private readonly IEscuelaRepository _escuelaRepository;
        private readonly IAlumnoRepository _alumnoRepository;
        public AlumnoService(IEscuelaRepository escuelaRepository, IAlumnoRepository alumnoRepository)
        {
            _escuelaRepository = escuelaRepository;
            _alumnoRepository = alumnoRepository;
        }
        public async Task<AlumnoDTO> ActualizaAlumno(AlumnoDTO alumnoDTO)
        {
            var existingAlumno = await _alumnoRepository.Read(alumnoDTO.Uuid);
            if (existingAlumno == null)
                throw new KeyNotFoundException("El alumno no existe.");
            if (alumnoDTO.escuela == null)
                throw new ArgumentException("El alumno debe estar asociado a una escuela.");
            var alumno_domain = new Alumno(existingAlumno.Id, existingAlumno.Nombre, existingAlumno.Apellido, existingAlumno.FechaNacimiento, existingAlumno.escuela!.Id, existingAlumno.Uuid);
            var escuela = await _escuelaRepository.Read(alumnoDTO.escuela.UUID);
            if (escuela == null)
                throw new KeyNotFoundException("La escuela no existe.");
            alumno_domain.ActualizarAlumno(alumnoDTO.Nombre, alumnoDTO.Apellido, alumnoDTO.FechaNacimiento, escuela.Id);
            var alumno = await _alumnoRepository.Update(alumno_domain);
            return alumno;
        }
        public async Task<AlumnoDTO> ActualizaNombreAlumno(AlumnoDTO alumnoDTO)
        {
            var existingAlumno = await _alumnoRepository.Read(alumnoDTO.Uuid);
            if (existingAlumno == null)
                throw new KeyNotFoundException("El alumno no existe.");
            var alumno_domain = new Alumno(existingAlumno.Id, existingAlumno.Nombre, existingAlumno.Apellido, existingAlumno.FechaNacimiento, existingAlumno.escuela!.Id, existingAlumno.Uuid);
            alumno_domain.ActualizarNombre(alumnoDTO.Nombre);
            var alumno = await _alumnoRepository.UpdateName(alumno_domain);
            return alumno;
        }
        public async Task<AlumnoDTO> ActualizaApellidoAlumno(AlumnoDTO alumnoDTO)
        {
            var existingAlumno = await _alumnoRepository.Read(alumnoDTO.Uuid);
            if (existingAlumno == null)
                throw new KeyNotFoundException("El alumno no existe.");
            var alumno_domain = new Alumno(existingAlumno.Id, existingAlumno.Nombre, existingAlumno.Apellido, existingAlumno.FechaNacimiento, existingAlumno.escuela!.Id, existingAlumno.Uuid);
            alumno_domain.ActualizarApellido(alumnoDTO.Apellido);
            var alumno = await _alumnoRepository.UpdateApellido(alumno_domain);
            return alumno;
        }
        public async Task<AlumnoDTO> ActualizaFechaNacimientoAlumno(AlumnoDTO alumnoDTO)
        {
            var existingAlumno = await _alumnoRepository.Read(alumnoDTO.Uuid);
            if (existingAlumno == null)
                throw new KeyNotFoundException("El alumno no existe.");
            var alumno_domain = new Alumno(existingAlumno.Id, existingAlumno.Nombre, existingAlumno.Apellido, existingAlumno.FechaNacimiento, existingAlumno.escuela!.Id, existingAlumno.Uuid);
            alumno_domain.ActualizarFechaNacimiento(alumnoDTO.FechaNacimiento);
            var alumno = await _alumnoRepository.UpdateDate(alumno_domain);
            return alumno;
        }
        public async Task<AlumnoDTO> ActualizaEscuelaAlumno(AlumnoDTO alumnoDTO)
        {
            var existingAlumno = await _alumnoRepository.Read(alumnoDTO.Uuid);
            if (existingAlumno == null)
                throw new KeyNotFoundException("El alumno no existe.");
            if (alumnoDTO.escuela == null)
                throw new ArgumentException("El alumno debe estar asociado a una escuela.");

            var alumno_domain = new Alumno(existingAlumno.Id, existingAlumno.Nombre, existingAlumno.Apellido, existingAlumno.FechaNacimiento, existingAlumno.escuela!.Id, existingAlumno.Uuid);

            var escuela = await _escuelaRepository.Read(alumnoDTO.escuela.UUID);
            if (escuela == null)
                throw new KeyNotFoundException("La escuela no existe.");
            alumno_domain.ActualizarEscuela(escuela.Id);

            var alumno = await _alumnoRepository.UpdateEscuela(alumno_domain);

            return alumno;
        }

        public async Task<AlumnoDTO> CrearAlumno(AlumnoDTO alumnoDTO)
        {
            if (alumnoDTO.escuela == null)
                throw new ArgumentException("El alumno debe estar asociado a una escuela.");
            var escuela = await _escuelaRepository.Read(alumnoDTO.escuela.UUID);
            if (escuela == null)
                throw new KeyNotFoundException("La escuela no existe.");
            var alumno_domain = Alumno.Create(alumnoDTO.Nombre, alumnoDTO.Apellido, alumnoDTO.FechaNacimiento, escuela.Id);
            var alumno = await _alumnoRepository.Create(alumno_domain);
            return alumno;
        }

        public async Task<AlumnoDTO> EliminaAlumno(Guid UUID)
        {
            var alumno = await _alumnoRepository.Delete(UUID);
            return alumno;
        }

        public async Task<AlumnoDTO> ObtenAlumno(Guid UUID)
        {
            var alumno = await _alumnoRepository.Read(UUID);
            if (alumno == null)
                throw new KeyNotFoundException("El alumno no existe.");
            return alumno;
        }

        public async Task<List<AlumnoDTO>> ObtenAlumnos()
        {
            var alumnos = await _alumnoRepository.ReadAll();
            return alumnos;
        }
    }
}
