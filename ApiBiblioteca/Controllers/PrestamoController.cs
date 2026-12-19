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
        public IHttpActionResult Post(Prestamo prestamo)   // 15). Se implemento un tri catch debido a que la execpcion nos estaba retornando el error directamente en visual y no en swagger
        {
            try  // indica a c# que intente ejecutar el cod dentro de las llaves
            {
                _prestamo.InsertarPrestamo(prestamo);
                return Ok("Prestamo insertadoCorrectamente");
            }

            catch (Exception ex)  // catch Captura la excepcion ocurrida dentro del try, es el tipo general de excepcion que queremos capturar, ex es la variable donde se guarda esa excepcion
            {
                return BadRequest(ex.Message);  // BadRequest genera una respuesta HTTP 400, Y ex.message obtiene el texto escrito en nuestro throw
            }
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

        [HttpPut]

        [Route("api/Prestamo/{id}/devolucion")] //Como hay dos metodos PUT el controlador no sabe a cual llamar al momento de hacer la peticion por eso se implemente esta linea de codigo la cul indica la ruta de nuestro metodo
        public IHttpActionResult Put(int id, DateTime FechaDevolucion)
        {
            _prestamo.DevolucionLibro(id, FechaDevolucion);
            return Ok("Fecha ingresada con exito");
        }

    }
}