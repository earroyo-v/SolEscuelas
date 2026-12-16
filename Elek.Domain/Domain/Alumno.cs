using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elek.Domain.Domain
{
    public class Alumno
    {
        public int Id { get; private set; }

        public string Nombre { get; private set; } = null!;

        public string Apellido { get; private set; } = null!;

        public DateTime FechaNacimiento { get; private set; }

        public int IdEscuela { get; private set; }

        public Guid Uuid { get; private set; }

        private Alumno() { }

        public Alumno(string nombre, string apellido, DateTime fechaNacimiento,int idEscuela)
        {
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
            IdEscuela = idEscuela;
            Uuid = Guid.NewGuid();
        }
        public Alumno(int id, string nombre, string apellido, DateTime fechaNacimiento, int idEscuela, Guid uuid)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
            IdEscuela = idEscuela;
            Uuid = uuid;
        }

        public static Alumno Create(string nombre, string apellido, DateTime fechaNacimiento, int idEscuela)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));
            }
            if (fechaNacimiento == default)
            {
                throw new ArgumentException("La fecha de nacimiento no puede estar vacía.", nameof(fechaNacimiento));
            }
            if (string.IsNullOrWhiteSpace(apellido))
            {
                throw new ArgumentException("El apellido no puede estar vacío.", nameof(apellido));
            }
            return new Alumno(nombre, apellido, fechaNacimiento, idEscuela);
        }

        public void ActualizarAlumno(string newNombre, string newApellido, DateTime newFechaNacimiento, int newIdEscuela)
        {
            if (string.IsNullOrWhiteSpace(newNombre))
            {
                throw new ArgumentException("El nombre no puede estar vacío.", nameof(newNombre));
            }
            if (string.IsNullOrWhiteSpace(newApellido))
            {
                throw new ArgumentException("El apellido no puede estar vacío.", nameof(newApellido));
            }
            if (newFechaNacimiento == default)
            {
                throw new ArgumentException("La fecha de nacimiento no puede estar vacía.", nameof(newFechaNacimiento));
            }
            Nombre = newNombre;
            Apellido = newApellido;
            FechaNacimiento = newFechaNacimiento;
            IdEscuela = newIdEscuela;
        }
        public void ActualizarNombre(string newNombre)
        {
            if (string.IsNullOrWhiteSpace(newNombre))
            {
                throw new InvalidOperationException("El nombre no puede estar vacío.");
            }
            if (newNombre == Nombre)
            {
                throw new InvalidOperationException("No se realizaron cambios en el profesor.");
            }
            Nombre = newNombre;
        }
        public void ActualizarApellido(string newApellido)
        {
            if (string.IsNullOrWhiteSpace(newApellido))
            {
                throw new InvalidOperationException("El apellido no puede estar vacío.");
            }
            if (newApellido == Apellido)
            {
                throw new InvalidOperationException("No se realizaron cambios en el profesor.");
            }
            Apellido = newApellido;
        }

        public void ActualizarFechaNacimiento(DateTime newFechaNacimiento)
        {
            if (newFechaNacimiento == default)
            {
                throw new InvalidOperationException("La fecha de nacimiento no puede estar vacía.");
            }
            if (newFechaNacimiento == FechaNacimiento)
            {
                throw new InvalidOperationException("No se realizaron cambios en la fecha de nacimiento.");
            }
            FechaNacimiento = newFechaNacimiento;
        }
        public void ActualizarEscuela(int newIdEscuela)
        {
            if (newIdEscuela <= 0)
            {
                throw new InvalidOperationException("El ID de la escuela no puede ser menor o igual a cero.");
            }
            if (newIdEscuela == IdEscuela)
            {
                throw new InvalidOperationException("No se realizaron cambios en la escuela.");
            }
            IdEscuela = newIdEscuela;
        }
    }
}
