using Elek.Application.Services.Alumnos.DTO;
using Elek.Application.Services.Profesores.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elek.Application.Services.Alumnos
{
    public interface IAlumnoService
    {
        public Task<AlumnoDTO> CrearAlumno(AlumnoDTO alumnoDTO);
        public Task<AlumnoDTO> ObtenAlumno(Guid UUID);
        public Task<List<AlumnoDTO>> ObtenAlumnos();
        public Task<AlumnoDTO> ActualizaAlumno(AlumnoDTO alumnoDTO);
        public Task<AlumnoDTO> ActualizaNombreAlumno(AlumnoDTO alumnoDTO);
        public Task<AlumnoDTO> ActualizaApellidoAlumno(AlumnoDTO alumnoDTO);
        public Task<AlumnoDTO> ActualizaFechaNacimientoAlumno(AlumnoDTO alumnoDTO);
        public Task<AlumnoDTO> ActualizaEscuelaAlumno(AlumnoDTO alumnoDTO);
        public Task<AlumnoDTO> EliminaAlumno(Guid UUID);
    }
}
