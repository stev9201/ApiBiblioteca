using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Datos   /// 1 creamos los modelos 
{
    public class Libro
    {
        public int Id_Libro { get; set; }
        public int Id_Autor { get; set; }
        public string Titulo { get; set; }
        public int Año_De_Publicacion { get; set; }


    }
}
