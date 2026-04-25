using Datos.Repositories;
using Entidades.Models;

namespace Negocio.Services
{
    public class RutaService
    {
        private readonly RutaRepository repository;

        public RutaService()
        {
            repository = new RutaRepository();
        }

        public void Guardar(Ruta ruta)
        {
            repository.Insertar(ruta);
        }
    }
}