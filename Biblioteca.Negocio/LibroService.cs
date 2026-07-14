using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Datos;

namespace Biblioteca.Negocio
{
    public class LibroService : ILibroService
    {
        private ILibroRepository _repo;

        public LibroService(ILibroRepository repo)
        {
            _repo = repo;
        
        }

        public void EditarLibro(Libro libro)
        {
            _repo.EditarLibro(libro);
        }

        public void EliminarLibro(int id)
        {
            _repo.EliminarLibro(id);
        }

        public void InsertarLibro(Libro libro)
        {
            _repo.InsertarLibro(libro);
        }

        public Libro ObtenerLibroPorId(int id)
        {
          return _repo.ObtenerLibroPorId(id);
        }

        public List<Libro> ObtenerLibros()
        {
            return _repo.ObtenerLibros();
        }
    }
}
