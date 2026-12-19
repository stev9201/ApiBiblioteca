using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Datos;


namespace Biblioteca.Negocio
{
    public class AutorService : IAutorService  // 7). Implementamos la interfaz IAutorService
    {
        private IAutorRepository _repo;   // Autorservice necesita comunicarse con la capa de datos para ello se crea la variable _repo que almacenara un repository

        public AutorService(IAutorRepository repo) // Este es el constructor donde se almacenara el objeto temporal
        {
            _repo = repo; // El objeto se almacenara dentro de la variable _repo
            
        }

        public void EditarAutor(Autor autor)
        {
            _repo.ActualizarAutor(autor);

        }

        public void EliminarAutor(int id)
        {
            _repo.EliminarAutor(id);
        }

        public void InsertarAutor(Autor autor)
        {
             _repo.InsertarAutor(autor);
        }

        public List<Autor> ObtenerAutores()
        {           
          return  _repo.ObtenerAutores();        
        }

        public Autor ObtenerAutorPorId(int id)
        {
            return _repo.ObtenerAutorPorId(id);
        }
    }
    
}
