using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Datos  // 1 creamos los modelos
{
    public class Prestamo
    {
        public int Id_Prestamo { get; set; }

        public int Id_Libro { get; set; }

        public string Nombre_Estudiante { get; set; }

        public DateTime Fecha_Prestamo { get; set; }


    }
}
