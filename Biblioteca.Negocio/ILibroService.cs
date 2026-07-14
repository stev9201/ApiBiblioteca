using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Datos;

namespace Biblioteca.Negocio
{
    public interface ILibroService
    {
        List<Libro> ObtenerLibros();
        Libro ObtenerLibroPorId(int id);
        void EditarLibro(Libro libro);
        void InsertarLibro(Libro libro);
        void EliminarLibro(int id);
    }
}
