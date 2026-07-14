using Biblioteca.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http; // Libreria en donde se encuentra la clase ApiController
using Biblioteca.Datos;



namespace ApiBiblioteca.Controllers
{
    public class AutorController : ApiController  // 8) Esta clase hereda ApliContrller y entinde que maneja solicitudes http 
    {
        private IAutorService _service; // Aquí se guardará el objeto (la herramienta) que use el controlador. 
                                        // Es 'private' para que nadie de afuera la modifique y '_service' por convención

        public AutorController(IAutorService service)  // El constructor. Se llama igual que la clase. 
                                                       // Aquí el controlador DECLARA que necesita obligatoriamente una herramienta que cumpla con IAutorService.
                                                       // El framework de .NET busca esa herramienta y se la pasa en el parámetro 'service
        {
            _service = service; // Guardamos la herramienta recibida ('service') en nuestra variable de clase ('_service').
                                // Así, cualquier otro método del controlador podrá usarla más adelante

        }

        [HttpGet] // Atributo que le indica a .net que el metodo responde a peticiones http de tipo get
        public List<Autor> Get()  // es un metodo publico que devuelve un tipo de dato tipo lista de objetos Autor y Get() es el nombre del metodo.
        {
            return _service.ObtenerAutores();  // devuelve un resultado, _service es la variable decalarada arriba que contiene el objeto de AutorService y      
        }                                      // ObtenerAurores es el nombre del metodo del service

        [HttpGet] // metodo para traer un Autor por Id
        public Autor Get(int id) 
        {
            return _service.ObtenerAutorPorId(id);       
        }


        [HttpPost] // Atributo que le indica a .Net que el metodo responde a solicitudes http de tipo post insertar

        public IHttpActionResult Post(Autor autor) // Metodo publico, IActionResult representa una respuesta HTTP que devuelve un mensaje , post es el nombre del metodo y Autor autor el objeto que recibe por parte del clienbte
        {
            _service.InsertarAutor(autor); // Comunicacion entre el repository y el service
            return Ok("Autor insertado exitosamente"); // devuelve un mensaje 200 ok
        }

        [HttpPut]  // Atributo que recibe solicitudes   HTTP tipo put actualizar
        public IHttpActionResult Put (int id, Autor autor) // Metodo que que recibe dos parametros 1, un id solicitado por el cliente y un objeto autor que es el body de la solicitud del cliente
        {

            autor.Id_Autor = id; // El objeton Autor recibe el id solicitado por el cliente = id, id = 5
            _service.EditarAutor(autor); // Se implementa el objeto al la base
            return Ok("Autor actualizado correctamente"); // Devuelve una confirmacion o mensaje

        }

        [HttpDelete]  //Atributo que recibe peticiones HTTP Delete Eliminar 
        public IHttpActionResult Delete(int id)  // Metodo que recibe un parametro id
        {
            _service.EliminarAutor(id); // Comunicacion entre el reposotory y el servicio
            return Ok("Autor eliminado correctamentre"); // Devuelve un mensaje 
        
        }

    }
}