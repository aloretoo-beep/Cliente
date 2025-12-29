using Clientes.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clientes.Controllers
{
    [ApiController]
    [Route("/cliente/get/v1")]

    public class ClienteController : ControllerBase
    {
        private readonly ILogger<ClienteController> _logger;
        private readonly IClienteService _clienteService;


        public ClienteController(ILogger<ClienteController> logger, IClienteService clienteService)
        {
            _logger = logger;
            _clienteService = clienteService;
        }


        [Authorize]
        [HttpGet("getcliente")]
        public async Task<object> GetCliente(int id)
        {

            try
            {

                if (id.ToString() == "" || id <= 0)
                {
                    _logger.LogWarning(id, "Id inválido recibido: {cod}");
                    return BadRequest("El id debe ser mayor a cero.");
                }

                var cliente = _clienteService.GetCliente(id);

                if (cliente == null)
                {
                    _logger.LogInformation("Cliente no encontrado: {Id}", id);
                    return NotFound();
                }

                return cliente;


            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error al obtener cliente {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }


        }

        [Authorize]
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("JWT válido");
        }

        [HttpGet("getJWT")]
        public async Task<object> GetJwt()
        {
            return _clienteService.GetJWT();

        }




    }
}
