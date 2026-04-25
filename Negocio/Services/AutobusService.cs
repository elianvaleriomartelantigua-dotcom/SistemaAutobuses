using Datos.Repositories;
using Entidades.Models;

namespace Negocio.Services
{
    public class AutobusService
    {
        private readonly AutobusRepository repository;

        public AutobusService()
        {
            repository = new AutobusRepository();
        }

        public void Guardar(Autobus autobus)
        {
            repository.Insertar(autobus);
        }
    }
}