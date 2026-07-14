using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Datos     // 4 creacion de las interfaces
{
   public interface IAutorRepository  // nombre de la interfaz
    {
        List<Autor> ObtenerAutores(); // metodo para traer un listado de autores
        Autor ObtenerAutorPorId(int id); // metodo para obtener un autor por id
        void InsertarAutor(Autor autor);  // metodo para insertar un autor 
        void ActualizarAutor(Autor autor); // metodo para actualizar un autor
        void EliminarAutor(int id);  // metodo para eliminar un autor por id 

    }
}
