using ContainRs.Application.Repositories;
using ContainRs.Application.UseCases;
using ContainRs.Domain.Models.ValuesObjects;
using ContainRs.WebApp.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace ContainRs.WebApp.Controllers.Api
{
    [ApiController]
    [Route("api/consultar")]
    public class ConsultarClienteApiController : ControllerBase
    {
        private readonly IClienteRepository _repository;

        public ConsultarClienteApiController(IClienteRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync([FromQuery] string? estado)
        {
            var useCase = new ConsultarCliente(UfConverter.Converter(estado), _repository);
            var clientes = await useCase.ExecutarAsync();
            return Ok(clientes.Select(c => new ClienteResponse(c.Id.ToString(), c.Nome, c.Email.Value.ToString())));
        }
    }
}
