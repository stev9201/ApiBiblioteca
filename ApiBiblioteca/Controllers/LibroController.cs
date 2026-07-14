using Biblioteca.Datos;
using Biblioteca.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ApiBiblioteca.Controllers
{
    public class LibroController : ApiController

    {
        private ILibroService _libro;

        public LibroController(ILibroService libro)
        {
            _libro = libro;
        }


        [HttpGet]
        public List<Libro> Get()
        {
            return _libro.ObtenerLibros();      
        }

        [HttpGet]
        public Libro Get(int id)
        {

            return _libro.ObtenerLibroPorId(id);
        
        }

        [HttpPost]
        public IHttpActionResult Post(Libro libro)
        {
            _libro.InsertarLibro(libro);
            return Ok("Libro Insertado correctamente");

        }


        [HttpPut]
        public IHttpActionResult Put(int id, Libro libro)
        {
            libro.Id_Libro = id;
            _libro.EditarLibro(libro);
            return Ok("Libro actualizado en sistema");
        
        }


        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {

            _libro.EliminarLibro(id);
            return Ok("¡El Libro ha sido eliminado!");
        }
    }
}