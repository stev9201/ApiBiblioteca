using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Datos;

namespace Biblioteca.Negocio
{
    public class PrestamoService : IPrestamoService
    {
        private IPrestamoRepository _repo;

        public PrestamoService(IPrestamoRepository repo)
        {

            _repo = repo;

        }

        public void EditarPrestamo(Prestamo prestamo)
        {
            _repo.EditarPrestamo(prestamo);
        }

        public void EliminarPrestamo(int id)
        {
            _repo.EliminarPrestamo(id);
        }

        public void InsertarPrestamo(Prestamo prestamo)  // 12). Aca se modifico el metodo para que peuda tomar una decicion si el libro esta o no prestado
        {
            if (_repo.LibroEstaPrestado(prestamo.Id_Libro)) // _repo nos permite comunicarnos con el repository, LibroEstaPrestado es el nombre del metodo, prestamo.Id_Libro Aquí estamos accediendo a una propiedad del objeto prestamo.
            {
                throw new Exception("El libro ya esta prestado y no se encuentra disponible"); // throw	Lanza una excepción, new	Crea un nuevo objeto, Exception	Es la clase de C# que representa una excepción, "..."	Es el mensaje que acompaña a la excepción.
            }

            if (!PuedeSolicitarPrestamo(prestamo.Nombre_Estudiante))
            {
                throw new Exception("El estudiante ya tiene el máximo de préstamos permitidos");
            }

            _repo.InsertarPrestamo(prestamo); // Esta línea solamente se ejecutará si el if no lanza una excepción.
        }

        public List<Prestamo> ObtenerPrestamo()
        {
            return _repo.ObtenerPrestamos();
        }

        public Prestamo ObtenerPrestamoPorId(int id)
        {

            return _repo.ObtenerPrestamoPorId(id);
        }

        public void DevolucionLibro(int id, DateTime FechaDevolucion)
        {
            _repo.DevolucionLibro(id, FechaDevolucion);
        }

        public bool LibroEstaPrestado(int idLibro)
        {
            return _repo.LibroEstaPrestado(idLibro);
        }

        public int ContarPrestamosActivos(string nombreEstudiante)
        {
            return _repo.ContarPrestamosActivos(nombreEstudiante);
        }

        public bool PuedeSolicitarPrestamo(string nombreEstudiante) //14. Se crea la logica que a partir del nuemro retornado por contarprestamosactivos, si un usuario contiene mas de tres la consulta sera false de lo contario true.
        {
            int cantidad = _repo.ContarPrestamosActivos(nombreEstudiante);

            if (cantidad >= 3)
            {
                return false;
            }
            return true;
        }
    }
}
