using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Datos   // 4 creacion de las interfaces
{
   public interface ILibroRepository
    {
        List<Libro> ObtenerLibros();  // Metodo para obtener un listado de libros
        Libro ObtenerLibroPorId(int id);  // Metodo para obtener un libro por Id
        void EditarLibro(Libro libro);   // Metodo para editar un libro
        void InsertarLibro(Libro libro);  // Metodo para insertar un libro
        void EliminarLibro(int id);   // Metodo para eliminar un libro
    }
}
