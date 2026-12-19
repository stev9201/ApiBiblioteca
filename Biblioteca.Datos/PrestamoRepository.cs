using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace Biblioteca.Datos
{
    public class PrestamoRepository : IPrestamoRepository
    {
        public List<Prestamo> ObtenerPrestamos()

        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            var lista = connection.Query<Prestamo>("SELECT * FROM Prestamo").ToList();

            conexion.CerrarConexion();

            return lista;

        }

        public Prestamo ObtenerPrestamoPorId(int id)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "SELECT * FROM Prestamo WHERE Id_Prestamo = @Id_Prestamo";

            var lista = connection.QueryFirstOrDefault<Prestamo>(query, new { Id_Prestamo = id });

            conexion.CerrarConexion();

            return lista;

        }

        public void InsertarPrestamo(Prestamo prestamo)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "INSERT INTO Prestamo (Id_Libro, Nombre_Estudiante, Fecha_Prestamo) VALUES (@Id_Libro, @Nombre_Estudiante, @Fecha_Prestamo)";

            connection.Execute(query, prestamo);

            conexion.CerrarConexion();
        }

        public void EditarPrestamo(Prestamo prestamo)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "UPDATE Prestamo SET Nombre_Estudiante = @Nombre_Estudiante, Fecha_Prestamo = @Fecha_Prestamo WHERE Id_Prestamo = @Id_Prestamo";

            connection.Execute(query, prestamo);

            conexion.CerrarConexion();

        }

        public void EliminarPrestamo(int id)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "DELETE FROM Prestamo WHERE Id_Prestamo = @Id_Prestamo";

            connection.Execute(query, new {Id_Prestamo = id });

            conexion.CerrarConexion();
        
        }

        public void DevolucionLibro(int id, DateTime FechaDevolucion) // 10). Se crea el metodo y se le indican dos parametros el id del libro y la fecha de devolucion
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();
            string query = "UPDATE Prestamo SET Fecha_Devolucion = @Fecha_Devolucion WHERE Id_Prestamo = @Id_Prestamo";
            connection.Execute(query, new { Fecha_Devolucion = FechaDevolucion, Id_Prestamo = id}); // Creo una propiedaad Fecha_Devolucion y le asigno un valor que contiene la variable FechaDevolucion
            conexion.CerrarConexion();
        }


        public bool LibroEstaPrestado(int idLibro) // 11). Se crea un nuevo metodo el cual va a consultar en la BD si un libro contiene fecha de devolucion o si su campo es nulo, en caso de ser nulo significa que el libro se encuenra prtestado
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();
            string query = "SELECT COUNT (*) FROM Prestamo WHERE Id_Libro = @Id_Libro AND Fecha_Devolucion is NULL"; // SELECT COUNT(*): cuenta cuántos registros cumplen la condición y Fecha_Devolucion IS NULL: solamente considera préstamos que todavía no han sido devueltos.
            int cantidad = connection.ExecuteScalar<int>(query, new { Id_Libro = idLibro }); // ExecuteScalar<int>: obtiene un único valor numérico de la consulta.
            conexion.CerrarConexion();
            return cantidad > 0; // cantidad > 0: convierte el resultado en un booleano.
        }

        public int ContarPrestamosActivos(string nombreEstudiante) // 13 Se implementa el metodo que contara cuantos prestamos contiene un estudiante
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();
            string query = "SELECT COUNT(*) FROM Prestamo WHERE Nombre_Estudiante = @Nombre_Estudiante AND Fecha_Devolucion IS Null ";
            int cantidad = connection.ExecuteScalar<int>(query, new {Nombre_Estudiante = nombreEstudiante});
            conexion.CerrarConexion();
            return cantidad;

        }
    }
}
