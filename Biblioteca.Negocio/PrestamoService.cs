using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Datos;

namespace Biblioteca.Negocio
{
    public class PrestamoService : IPrestamoService
    {
        private IPrestamoRepository _repo;

        public PrestamoService(IPrestamoRepository repo)
        {

            _repo = repo;

        }

        public void EditarPrestamo(Prestamo prestamo)
        {
            _repo.EditarPrestamo(prestamo);
        }

        public void EliminarPrestamo(int id)
        {
            _repo.EliminarPrestamo(id);
        }

        public void InsertarPrestamo(Prestamo prestamo)
        {
            _repo.InsertarPrestamo(prestamo);
        }

        public List<Prestamo> ObtenerPrestamo()
        {
            return _repo.ObtenerPrestamos();
        }

        public Prestamo ObtenerPrestamoPorId(int id)
        {
            return _repo.ObtenerPrestamoPorId(id);
        }
    }
}
