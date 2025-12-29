using Clientes.Models;

namespace Clientes.Repository
{
    public interface IRepositoryCliente
    {
         Cliente GetCliente(int id);
    }
}