using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Datos    // 4 creacion de las interfaces
{
    public interface IPrestamoRepository
    {
        List<Prestamo> ObtenerPrestamos(); // Metodo para obtener un listado de prestamo 
        Prestamo ObtenerPrestamoPorId(int id); // metodo para obtener un prestamo por id
        void InsertarPrestamo(Prestamo prestamo);  // metodo para insertar un prestamo 
        void EditarPrestamo(Prestamo prestamo); // metodo para editar un prestamo
        void EliminarPrestamo(int id);  // metodo para eliminar un prestamo
        void DevolucionLibro(int id, DateTime fechaDevolucion); // se reciben dos parametros ya que necesitamos saber qué préstamo vamos a modificar y qué fecha vamos a guardar.
        bool LibroEstaPrestado(int idLibro); // Usamos bool por que solo puede devolver un true o false, en este caso si el libro ya tiene un prestamo (true) o no(false)
        int ContarPrestamosActivos(string nombreEstudiante); // usamos int ya que recibira un valor del un conteo y recibira el nombre del estudiante que queremos consultar
    }
}
