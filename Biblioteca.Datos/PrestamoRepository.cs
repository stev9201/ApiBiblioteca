using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace Biblioteca.Datos
{
    class PrestamoRepository : IPrestamoRepository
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

            string query = "SELECT FROM Prestamo WHERE Id_Prestamo = @Id_Prestamo";

            var lista = connection.QueryFirstOrDefault<Prestamo>(query, new { Id_Prestamo = id });

            conexion.CerrarConexion();

            return lista;

        }

        public void InsertarPrestamo(Prestamo prestamo)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "INSERT INTO Prestamo (Id_Prestamo, Id_Libro, Nombre_Estudiante, Fecha_Prestamo) VALUES (@Id_Prestamo, @Id_Libro, @Nombre_Estudiante, @Fecha_Prestamo)";

            var lista = connection.Execute(query, prestamo);

            conexion.CerrarConexion();
        }

        public void EditarPrestamo(Prestamo prestamo)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "SELECT FROM Prestamo SET Nombre_Estudiante = @Nombre_Estudiante, Fecha_Prestamo = @Fecha_Prestamo WHERE Id_Prestamo = @Id_Prestamo";

            var lista = connection.Execute(query, prestamo);

            conexion.CerrarConexion();

        }

        public void EliminarPrestamo(int id)
        {
            Conexion conexion = new Conexion();
            var connection = conexion.AbrirConexion();

            string query = "DELETE FROM Prestamo WHERE Id_Prestamo = @Id_Prestamo";

            var lista = connection.Execute(query, new {Id_Prestamo = id });

            conexion.CerrarConexion();
        
        }


    }
}
