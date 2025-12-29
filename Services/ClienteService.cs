using Clientes.Models;
using Clientes.Repository;

using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Clientes.Services
{
    public class ClienteService : IClienteService
    {
        private IRepositoryCliente _repositoryCliente;
        public ClienteService(IRepositoryCliente repositoryCliente)
        {
            _repositoryCliente = repositoryCliente;
        }

        public Cliente GetCliente(int id)
        {
            try
            {
                return _repositoryCliente.GetCliente(id);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }



        }

        public object GetJWT()
        {

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("9Fv!m2Z@Q8#xLr7T$A6eCkWbN5H0sPpJ"));

            var token = new JwtSecurityToken(
                claims: new[]
                {
                     new Claim(JwtRegisteredClaimNames.Sub, "usuario-prueba")
                },
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            Console.WriteLine(jwt);
            return jwt;
        }


    }
}