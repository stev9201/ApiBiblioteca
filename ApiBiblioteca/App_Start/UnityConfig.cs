using System.Web.Http;
using Unity;
using Unity.WebApi;
using Biblioteca.Negocio;
using Biblioteca.Datos;

namespace ApiBiblioteca  // este archivo se creó automáticamente en el instante en que instalaste el paquete NuGet Unity.WebApi en tu proyecto ApiBiblioteca.
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();


            // Services
            container.RegisterType<IAutorService, AutorService>();
            container.RegisterType<ILibroService, LibroService>();
            container.RegisterType<IPrestamoService, PrestamoService>();

            // Repository
            container.RegisterType<IAutorRepository, AutorRepository>();  //AutorRepositoryOracle>();  si a la tabla de autor se modifica la bd solo se cambia al final el tipo de BD por ejemplo Oracle.
            container.RegisterType<ILibroRepository, LibroRepository>();
            container.RegisterType<IPrestamoRepository, PrestamoRepository>();

            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(container);
        }
    }
}