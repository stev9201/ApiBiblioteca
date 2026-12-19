API Biblioteca

API REST desarrollada en C# con ASP.NET Web API y SQL Server para gestionar la información de una biblioteca.

El proyecto permite administrar autores, libros y préstamos, aplicando reglas de negocio para controlar la disponibilidad de los libros y la cantidad de préstamos activos por estudiante.

Tecnologías utilizadas

C#
ASP.NET Web API
.NET Framework
SQL Server
Dapper
Swagger
Unity (inyección de dependencias)

Arquitectura del proyecto

El proyecto está organizado en tres capas:

ApiBiblioteca:contiene los controladores y expone los endpoints de la API.

Biblioteca.Datos:contiene los modelos, la conexión a SQL Server y los repositorios encargados de consultar y modificar los datos.

Biblioteca.Negocio:contiene los servicios y las reglas de negocio de la aplicación.


Reglas de negocio

La API implementa las siguientes validaciones:

Un libro no puede prestarse si ya tiene un préstamo activo.
Cada estudiante puede tener máximo tres préstamos activos.
Al registrar la devolución de un libro, se actualiza la fecha de devolución del préstamo.

Documentación y pruebas

La API utiliza Swagger para visualizar, ejecutar y probar los endpoints disponibles.



Base de datos

El proyecto utiliza SQL Server como sistema de gestión de base de datos.

Para preparar la base de datos:

1. Abrir SQL Server Management Studio (SSMS).
2. Conectarse a una instancia de SQL Server.
3. Abrir el archivo `Biblioteca.sql`, ubicado en la raíz del proyecto.
4. Ejecutar el script para crear la base de datos, sus tablas, relaciones y registros de prueba.

Importante:El script crea una base de datos llamada Biblioteca. Si ya existe una base de datos con ese nombre, se debe evitar ejecutar el script nuevamente sin revisar su contenido.



Configuración de la conexión

La conexión a SQL Server se encuentra en la clase Conexion, dentro del proyecto Biblioteca.Datos.

Es necesario revisar la cadena de conexión y modificar el nombre del servidor según la instancia de SQL Server instalada en el equipo.

Ejemplo:

Server=localhost\\MSSQLSERVER01;Database=Biblioteca;Integrated Security=True

Server: nombre del servidor o instancia de SQL Server.
Database: nombre de la base de datos.

Integrated Security=True: utiliza la autenticación de Windows.

Cada desarrollador debe configurar esta cadena de acuerdo con su entorno local.



Cómo ejecutar el proyecto

1. Clonar o descargar este repositorio.
2. Abrir el archivo `ApiBiblioteca.sln` con Visual Studio.
3. Verificar que la base de datos `Biblioteca` esté creada en SQL Server.
4. Configurar la cadena de conexión en la clase `Conexion`.
5. Restaurar los paquetes NuGet de la solución.
6. Compilar el proyecto.
7. Ejecutar la API desde Visual Studio.

Pruebas con Swagger

Una vez iniciada la API, acceder a la interfaz de Swagger desde el navegador para consultar y probar los endpoints disponibles.

Desde Swagger se pueden realizar operaciones para gestionar autores, libros y préstamos.

