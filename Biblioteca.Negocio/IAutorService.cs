using Biblioteca.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Biblioteca.Negocio  
{
    public interface IAutorService  // 6). Implementamos la interfaz del servicio para cumpla las mismas reglas de la estructura
    {
        List<Autor> ObtenerAutores(); // Metodo para traer un listado de autores
        Autor ObtenerAutorPorId(int id); // Metodo para traer un listado de autores por Id
        void InsertarAutor(Autor autor); // Metodo para insertar un autor
        void EditarAutor(Autor autor); // Metodo para editar un autor
        void EliminarAutor(int id); // Metodo para eliminar un autor por Id
    }
}
