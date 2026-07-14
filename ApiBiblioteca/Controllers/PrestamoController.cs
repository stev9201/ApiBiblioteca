using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using Biblioteca.Negocio;
using Biblioteca.Datos;



namespace ApiBiblioteca.Controllers
{
    public class PrestamoController : ApiController
    {
        private IPrestamoService _prestamo;

        public PrestamoController(IPrestamoService prestamo)
        {
            _prestamo = prestamo;
        }


        [HttpGet]
        public List<Prestamo> Get()
        {

            return _prestamo.ObtenerPrestamo();  
        
        }

        [HttpGet]
        public Prestamo Get(int id)
        {

            return _prestamo.ObtenerPrestamoPorId(id);
        
        }

        [HttpPost]
        public IHttpActionResult Post(Prestamo prestamo)
        {
            _prestamo.InsertarPrestamo(prestamo);
            return Ok("Prestamo Insertado Correctamente");

        }

        [HttpPut]
        public IHttpActionResult Put(int id, Prestamo prestamo)
        {
            prestamo.Id_Prestamo = id;

            _prestamo.EditarPrestamo(prestamo);
            return Ok("Prestamo Editado con exito");
        
        }

        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {

            _prestamo.EliminarPrestamo(id);
            return Ok("Prestamo Eliminado Con Exito");
                    
        }

    }
}