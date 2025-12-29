using Clientes.Models;

namespace Clientes.Repository
{
    public class RepositoryCliente : IRepositoryCliente
    {
        public RepositoryCliente()
        {
        }
        public Cliente GetCliente(int id)
        {
            try
            {
                var datasetcliente = ClientesMock();
                var cliente = datasetcliente.Where(c => c.id == id).FirstOrDefault();

                return cliente;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }



        }


        private static List<Cliente> ClientesMock()
        {
            var clientes = Enumerable.Range(1, 10)
            .Select(i => new Cliente
            {
                id = i,
                nombre = $"Cliente {i}",
                fecha_creacion = DateTime.UtcNow.AddDays(-i)
            })
            .ToList();
            return clientes;

        }


    }
}