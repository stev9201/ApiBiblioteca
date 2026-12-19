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
        void DevolucionLibro(int id, DateTime FechaDevolucion);
        bool LibroEstaPrestado(int idLibro); //  bool devuelve un true o un false
        int ContarPrestamosActivos(string nombreEstudiante); // Devuelve un numero entero
        bool PuedeSolicitarPrestamo(string nombreEstudiante);
    }
}