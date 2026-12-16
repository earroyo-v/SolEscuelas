using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elek.Domain.Domain
{
    public class Profesor
    {
        public int Id { get; private set; }

        public string Nombre { get; private set; } = null!;

        public string Apellido { get; private set; } = null!;

        public int IdEscuela { get; private set; }

        public Guid Uuid { get; private set; }

        private Profesor() { }

        public Profesor(string nombre, string apellido, int idEscuela)
        {
            Nombre = nombre;
            Apellido = apellido;
            IdEscuela = idEscuela;
            Uuid = Guid.NewGuid();
        }
        public Profesor(int id, string nombre, string apellido, int idEscuela, Guid uuid)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            IdEscuela = idEscuela;
            Uuid = uuid;
        }

        public static Profesor Create(string nombre, string apellido, int idEscuela)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));
            }
            if (string.IsNullOrWhiteSpace(apellido))
            {
                throw new ArgumentException("El apellido no puede estar vacío.", nameof(apellido));
            }
            return new Profesor(nombre, apellido, idEscuela);
        }

        public void Update(string newNombre, string newApellido, int newIdEscuela)
        {
            if (string.IsNullOrWhiteSpace(newNombre))
            {
                throw new ArgumentException("El nombre no puede estar vacío.", nameof(newNombre));
            }
            if (string.IsNullOrWhiteSpace(newApellido))
            {
                throw new ArgumentException("El apellido no puede estar vacío.", nameof(newApellido));
            }
            Nombre = newNombre;
            Apellido = newApellido;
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
        public void ActualizarEscuela(int newIdEscuela)
        {
            if (newIdEscuela <= 0)
            {
                throw new InvalidOperationException("El ID de la escuela no puede ser menor o igual a cero.");
            }
            if (newIdEscuela == IdEscuela)
            {
                throw new InvalidOperationException("No se realizaron cambios en el profesor.");
            }
            IdEscuela = newIdEscuela;
        }
    }
}
