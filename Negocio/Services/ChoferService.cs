using Datos.Repositories;
using Entidades.Models;

namespace Negocio.Services
{
    public class ChoferService
    {
        private readonly ChoferRepository repository;

        public ChoferService()
        {
            repository = new ChoferRepository();
        }

        public void Guardar(Chofer chofer)
        {
            repository.Insertar(chofer);
        }
    }
}