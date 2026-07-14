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
    }
}
