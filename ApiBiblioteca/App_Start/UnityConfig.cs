using System.Web.Http;
using Unity;
using Unity.WebApi;
using Biblioteca.Negocio;
using Biblioteca.Datos;

namespace ApiBiblioteca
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
            container.RegisterType<IAutorRepository, AutorRepository>();
            container.RegisterType<ILibroRepository, LibroRepository>();
            container.RegisterType<IPrestamoRepository, PrestamoRepository>();

            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(container);
        }
    }
}