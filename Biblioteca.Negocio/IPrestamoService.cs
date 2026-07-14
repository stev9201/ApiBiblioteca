using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Datos;

namespace Biblioteca.Negocio
{
    public interface IPrestamoService
    {
        List<Prestamo> ObtenerPrestamo();
        Prestamo ObtenerPrestamoPorId(int id);
        void EditarPrestamo(Prestamo prestamo);
        void InsertarPrestamo(Prestamo prestamo);
        void EliminarPrestamo(int id);
    }
}
