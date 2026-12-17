using Elek.Application.Services.Alumnos.DTO;
using Elek.Application.Services.Profesores.DTO;
using Elek.Domain.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elek.Application.Repositories
{
    public interface IAlumnoRepository
    {
        public Task<AlumnoDTO> Create(Alumno user);
        public Task<AlumnoDTO> Read(Guid UUID);
        public Task<List<AlumnoDTO>> ReadAll();
        public Task<AlumnoDTO> Update(Alumno user);
        public Task<AlumnoDTO> UpdateName(Alumno user);
        public Task<AlumnoDTO> UpdateApellido(Alumno user);
        public Task<AlumnoDTO> UpdateDate(Alumno user);
        public Task<AlumnoDTO> UpdateEscuela(Alumno user);
        public Task<AlumnoDTO> Delete(Guid UUID);
    }
}
