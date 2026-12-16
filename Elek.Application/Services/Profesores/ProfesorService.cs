using Elek.Application.Services.Profesores.DTO;
using Elek.Application.Services.Profesores.Mappers;
using Elek.Domain.Domain;
using Elek.Application.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elek.Application.Services.Profesores
{
    public class ProfesorService : IProfesorService
    {
        private readonly IEscuelaRepository _escuelaRepository;
        private readonly IProfesorRepository _profesorRepository;
        public ProfesorService(IEscuelaRepository escuelaRepository, IProfesorRepository profesorRepository)
        {
            _escuelaRepository = escuelaRepository;
            _profesorRepository = profesorRepository;
        }
        public async Task<ProfesorDTO> ActualizaProfesor(ProfesorDTO profesorDTO)
        {
            var existingProfesor = await _profesorRepository.Read(profesorDTO.Uuid);
            if (existingProfesor == null)
                throw new KeyNotFoundException("El profesor no existe.");
            if (profesorDTO.escuela == null)
                throw new ArgumentException("El profesor debe estar asociado a una escuela.");            
            var profesor_domain = new Profesor(existingProfesor.Id, existingProfesor.Nombre, existingProfesor.Apellido, existingProfesor.escuela!.Id, existingProfesor.Uuid);
            
            var escuela = await _escuelaRepository.Read(profesorDTO.escuela.UUID);
            if (escuela == null)
                throw new KeyNotFoundException("La escuela no existe.");
            profesor_domain.Update(profesorDTO.Nombre, profesorDTO.Apellido, escuela.Id);

            var profesor = await _profesorRepository.Update(profesor_domain);
            return profesor;
        }
        public async Task<ProfesorDTO> ActualizaNombreProfesor(ProfesorDTO profesorDTO)
        {
            var existingProfesor = await _profesorRepository.Read(profesorDTO.Uuid);
            if (existingProfesor == null)
                throw new KeyNotFoundException("El profesor no existe.");
            var profesor_domain = new Profesor(existingProfesor.Id, existingProfesor.Nombre, existingProfesor.Apellido, existingProfesor.escuela!.Id, existingProfesor.Uuid);
            profesor_domain.ActualizarNombre(profesorDTO.Nombre);
            var profesor = await _profesorRepository.UpdateName(profesor_domain);
            return profesor;
        }
        public async Task<ProfesorDTO> ActualizaApellidoProfesor(ProfesorDTO profesorDTO)
        {
            var existingProfesor = await _profesorRepository.Read(profesorDTO.Uuid);
            if (existingProfesor == null)
                throw new KeyNotFoundException("El profesor no existe.");
            var profesor_domain = new Profesor(existingProfesor.Id, existingProfesor.Nombre, existingProfesor.Apellido, existingProfesor.escuela!.Id, existingProfesor.Uuid);
            profesor_domain.ActualizarApellido(profesorDTO.Apellido);
            var profesor = await _profesorRepository.UpdateApellido(profesor_domain);
            return profesor;
        }

        public async Task<ProfesorDTO> ActualizaEscuelaProfesor(ProfesorDTO profesorDTO)
        {
            var existingProfesor = await _profesorRepository.Read(profesorDTO.Uuid);
            if (existingProfesor == null)
                throw new KeyNotFoundException("El profesor no existe.");
            if (profesorDTO.escuela == null)
                throw new ArgumentException("El profesor debe estar asociado a una escuela.");            
            
            var profesor_domain = new Profesor(existingProfesor.Id, existingProfesor.Nombre, existingProfesor.Apellido, existingProfesor.escuela!.Id, existingProfesor.Uuid);
            
            var escuela = await _escuelaRepository.Read(profesorDTO.escuela.UUID);
            if (escuela == null)
                throw new KeyNotFoundException("La escuela no existe.");
            profesor_domain.ActualizarEscuela(escuela.Id);
            
            var profesor = await _profesorRepository.UpdateEscuela(profesor_domain);

            return profesor;
        }

        public async Task<ProfesorDTO> CrearProfesor(ProfesorDTO profesorDTO)
        {
            if (profesorDTO.escuela == null)
                throw new ArgumentException("El profesor debe estar asociado a una escuela.");
            var escuela = await _escuelaRepository.Read(profesorDTO.escuela.UUID);
            if (escuela == null)
                throw new KeyNotFoundException("La escuela no existe.");
            var profesor_domain = Profesor.Create(profesorDTO.Nombre, profesorDTO.Apellido, escuela.Id);
            var profesor = await _profesorRepository.Create(profesor_domain);
            return profesor;
        }

        public async Task<ProfesorDTO> EliminaProfesor(Guid UUID)
        {
            var profesor = await _profesorRepository.Delete(UUID);
            return profesor;
        }

        public async Task<ProfesorDTO> ObtenProfesor(Guid UUID)
        {
            var profesor = await _profesorRepository.Read(UUID);
            if (profesor == null)
                throw new KeyNotFoundException("El profesor no existe.");
            return profesor;
        }

        public async Task<List<ProfesorDTO>> ObtenProfesores()
        {
            var profesores = await _profesorRepository.ReadAll();
            return profesores;
        }
    }
}
