using Clientes.Models;

namespace Clientes.Services
{
    public interface IClienteService
    {
          Cliente GetCliente(int id);
          object GetJWT();
    }
}