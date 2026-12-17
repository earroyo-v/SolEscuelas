using Elek.Application.Repositories;
using Elek.Application.Services.Alumnos.DTO;
using Elek.Application.Services.Profesores.DTO;
using Elek.Domain.Domain;
using Elek.Infrastructure.Mappers;
using Elek.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elek.Infrastructure.Implementation
{
    public class AlumnoImp : IAlumnoRepository
    {
        private readonly AppDbContext _context;
        public AlumnoImp(AppDbContext context)
        {
            _context = context;
        }
        public async Task<AlumnoDTO> Create(Alumno user)
        {
            var alumnos = await _context.AlumnosSP
            .FromSqlInterpolated($@"
                    EXECUTE dbo.sp_Alumnos_CRUD
                    @Accion = {"INSERT"},
                    @Nombre = {user.Nombre},
                    @Apellido = {user.Apellido},
                    @FechaNacimiento = {user.FechaNacimiento},
                    @IdEscuela = {user.IdEscuela},
                    @UUID = {user.Uuid}
                ")
            .AsNoTracking()
            .ToListAsync();

            var alumno = alumnos.FirstOrDefault();

            return alumno?.ToDTO()!;
        }

        public async Task<AlumnoDTO> Delete(Guid UUID)
        {
            var alumnos = await _context.AlumnosSP
            .FromSqlInterpolated($@"
                    EXECUTE dbo.sp_Alumnos_CRUD
                    @Accion = {"DELETE"},
                    @UUID = {UUID}
                ")
            .AsNoTracking()
            .ToListAsync();

            var alumno = alumnos.FirstOrDefault();

            return alumno?.ToDTO()!;
        }

        public async Task<AlumnoDTO> Read(Guid UUID)
        {
            var alumnos = await _context.AlumnosSP
            .FromSqlInterpolated($@"
                    EXECUTE dbo.sp_Alumnos_CRUD
                    @Accion = {"GET_UUID"},
                    @UUID = {UUID}
                ")
            .AsNoTracking()
            .ToListAsync();

            var alumno = alumnos.FirstOrDefault();

            return alumno?.ToDTO()!;
        }

        public async Task<List<AlumnoDTO>> ReadAll()
        {
            var alumnos = await _context.AlumnosSP.FromSqlInterpolated($@"
                    EXECUTE dbo.sp_Alumnos_CRUD
                    @Accion = {"GET_ALL"}
                    ")
                .AsNoTracking()
                .ToListAsync();
            return alumnos.Select(e => e.ToDTO()).ToList();
        }

        public async Task<AlumnoDTO> Update(Alumno user)
        {
            var alumnos = await _context.AlumnosSP
            .FromSqlInterpolated($@"
                    EXECUTE dbo.sp_Alumnos_CRUD
                    @Accion = {"UPDATE"},
                    @Nombre = {user.Nombre},
                    @Apellido = {user.Apellido},
                    @FechaNacimiento = {user.FechaNacimiento},
                    @IdEscuela = {user.IdEscuela},
                    @UUID = {user.Uuid}
                ")
            .AsNoTracking()
            .ToListAsync();

            var alumno = alumnos.FirstOrDefault();

            return alumno?.ToDTO()!;
        }
        public async Task<AlumnoDTO> UpdateName(Alumno user)
        {
            var alumnos = await _context.AlumnosSP
            .FromSqlInterpolated($@"
                    EXECUTE dbo.sp_Alumnos_CRUD
                    @Accion = {"UPDATE_NAME"},
                    @Nombre = {user.Nombre},
                    @UUID = {user.Uuid}
                ")
            .AsNoTracking()
            .ToListAsync();

            var alumno = alumnos.FirstOrDefault();

            return alumno?.ToDTO()!;
        }
        public async Task<AlumnoDTO> UpdateApellido(Alumno user)
        {
            var alumnos = await _context.AlumnosSP
            .FromSqlInterpolated($@"
                    EXECUTE dbo.sp_Alumnos_CRUD
                    @Accion = {"UPDATE_SUB"},
                    @Apellido = {user.Apellido},
                    @UUID = {user.Uuid}
                ")
            .AsNoTracking()
            .ToListAsync();

            var alumno = alumnos.FirstOrDefault();

            return alumno?.ToDTO()!;
        }
        public async Task<AlumnoDTO> UpdateDate(Alumno user)
        {
            var alumnos = await _context.AlumnosSP
            .FromSqlInterpolated($@"
                    EXECUTE dbo.sp_Alumnos_CRUD
                    @Accion = {"UPDATE_DATE"},
                    @FechaNacimiento = {user.FechaNacimiento},
                    @UUID = {user.Uuid}
                ")
            .AsNoTracking()
            .ToListAsync();

            var alumno = alumnos.FirstOrDefault();

            return alumno?.ToDTO()!;
        }
        public async Task<AlumnoDTO> UpdateEscuela(Alumno user)
        {
            var alumnos = await _context.AlumnosSP
            .FromSqlInterpolated($@"
                    EXECUTE dbo.sp_Alumnos_CRUD
                    @Accion = {"UPDATE_ESC"},
                    @IdEscuela = {user.IdEscuela},
                    @UUID = {user.Uuid}
                ")
            .AsNoTracking()
            .ToListAsync();

            var alumno = alumnos.FirstOrDefault();

            return alumno?.ToDTO()!;
        }
    }
}
