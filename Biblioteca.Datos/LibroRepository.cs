using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace Biblioteca.Datos
{
    public class LibroRepository : ILibroRepository
    {
        public List<Libro> ObtenerLibros()
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            var lista = connection.Query<Libro>("SELECT * FROM Libro").ToList();

            conexion.CerrarConexion();

            return lista;
        
        }

        public Libro ObtenerLibroPorId(int id)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "SELECT FROM Libro WHERE Id_Libro = @Id_Libro";

            var libro = connection.QueryFirstOrDefault<Libro>(query, new { Id_Libro = id });

            conexion.CerrarConexion();

            return libro;

        }

        public void InsertarLibro(Libro libro)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "INSERT INTO Libro (Id_Libro, Id_Autor, Titulo, Año_De_Publicacion ) VALUES (@Id_Libro, Id_Autor, @Año_De_Publicacion)";

            connection.Execute(query, libro);

            conexion.CerrarConexion();
        }

        public void EditarLibro(Libro libro)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "UPDATE Libro SET Id_Libro = @Id_Libro, Titulo = @Titulo, Año_De_Publicacion_ = @Año_De_Publicacion_ ";

            connection.Execute(query, libro);

            conexion.CerrarConexion();
        
        }

        public void EliminarLibro(int id)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "DELETE FROM Libro WHERE Id_Libro = @Id_Libro";

            connection.Execute(query, new {Id_Libro = id });

            conexion.CerrarConexion();
        
        }

    }
}
