using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;


namespace Biblioteca.Datos
{
    public class AutorRepository : IAutorRepository  // 5 Se implemaneta la interfaz (: InombreRepository)
    {
        public List<Autor> ObtenerAutores()  // refernciamos el primer metodo de tipo publico
        {
            Conexion conexion = new Conexion(); // Se intancia la conexion creada anteriomente (conexion.cs) y creamos un nuevo objeto (new Conexion)

            var connection = conexion.AbrirConexion(); // Var es un (Keyword) deduce el tipo de dato que recibe connection a partir del metodo (= conexion.AbrirConexion) en otras palabras var se convierte en sqlconnection 

            var lista = connection.Query<Autor>("SELECT * FROM Autor").ToList(); // La variable lista recibe la consulta SQL a travez de connection y realizada a la clase Autor y convierte el resulat en lista (ToList())

            conexion.CerrarConexion(); // cerramos la conexion

            return lista; // Le indicamos nos retorne la variable lista 
        }

        public Autor ObtenerAutorPorId(int id)  // Metodo para obtener un Autor por id

        {
            Conexion conexion = new Conexion(); // Instanciamos la conexion 
            var connection = conexion.AbrirConexion(); // abrimos la conexion

            string query = "SELECT * FROM Autor WHERE Id_Autor = @Id_Autor"; // Creamos la variable query que almacenara una consulta de tipo texto

            var Autor = connection.QueryFirstOrDefault<Autor>(query, new { Id_Autor = id }); // Buscar en la tabla Autor el registro cuyo Id_Autor  sea igual al Id recibido por el método y guardar en la variable autor.

            conexion.CerrarConexion(); // cerramos la conexion

            return Autor; // nos retorma el autor 

        }


        public void InsertarAutor(Autor autor) // metodo publico que recibe un objeto Autor y lo inserta, no devuleve nada por eso usa el void
        {
            Conexion conexion = new Conexion();  // Instanciamos la conexion
            var connection = conexion.AbrirConexion(); // Abrimos la conexion

            string query = "INSERT INTO Autor (Id_Autor, NombreAutor, Nacionalidad) VALUES (@Id_Autor, @NombreAutor, @Nacionalidad)"; // Se crea la consulta sql la cual inserta un nuevo Autor

            connection.Execute (query, autor); // Ejecuta el insert usando los datos que contiene el objeto autor, Guardar una consulta INSERT en la variable query.

            conexion.CerrarConexion(); // Cerramos la conexion
        
        }

        public void ActualizarAutor(Autor autor) // Metodo publico que recibe un objeto autor y lo actualiza
        {
            Conexion conexion = new Conexion(); // Se instancia la conexion
            var connection = conexion.AbrirConexion(); // Abrir la conexion

            string query = "UPDATE Autor SET Id_Autor = @Id_Autor, Nombre_Autor = @Nombre_Autor, Nacionalidad = Nacionalidad WHERE Id_Autor = @Id_Autor "; // Creamos la consulta slq

            connection.Execute(query, autor); // Ejecutamos la consulta

            conexion.CerrarConexion(); // cerramos conexion

        }

        public void EliminarAutor(int id) //Metodo que Elimina un autor por id como parametro
        {
            Conexion conexion = new Conexion(); // Instanciamos la conexion
            var connection = conexion.AbrirConexion(); // abrimos la conexion

            string query = "DELETE FROM Autor WHERE Id_Autor = @Id_Autor"; // Creamos la consulta sql

            connection.Execute(query, new { Id_Autor = id }); // Ejecutamos el query por Id

            conexion.CerrarConexion(); // Cerramos la conexion
        }
    }
}
