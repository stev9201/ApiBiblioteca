using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;


namespace Biblioteca.Datos
{
    public class Conexion
    {

        private SqlConnection conexion = new SqlConnection("Server=localhost\\MSSQLSERVER01;Database=Biblioteca;Integrated Security=True"); // 2 creamos e instanciamos la conexion


        public SqlConnection AbrirConexion() // 3 cramos el metodo para abrir la conexion

        {
            if (conexion.State == ConnectionState.Closed) // primero validamos el estado de la conexion con el condicional if para que este cerrada
            {
                conexion.Open();  // si se cumple la condicion anterior indicamos que se abra la conexion
            }
            return conexion;   // nos retornala conexion
        }


        public void CerrarConexion()  // Se crea un metodo cerrarConexion de acceso publico de tipo void es decir que no devuelve nada
        {
            if (conexion.State == ConnectionState.Open) // condicional
            {
                conexion.Close(); // si se cumple cierra la conexion 
            }

        }
        
    }

     
}
