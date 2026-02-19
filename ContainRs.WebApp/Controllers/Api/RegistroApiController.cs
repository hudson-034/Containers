using ContainRs.Application.Repositories;
using ContainRs.Application.UseCases;
using ContainRs.Domain.Models.ValuesObjects;
using ContainRs.WebApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ContainRs.WebApp.Controllers.Api
{
    public class RegistroApiController : Controller
    {
        private readonly IClienteRepository _repository;

        public RegistroApiController(IClienteRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        [Route("api/registro")]
        public async Task<IActionResult> CreateAsync(RegistroViewModel request)
        {
            var registro = new RegistrarCliente(
                _repository
                , request.Nome
                , new Email(request.Email)
                , new Cpf(request.CPF)
                , new Celular(request.Celular ?? "")
                , new Cep(request.CEP ?? "")
                , request.Rua ?? ""
                , request.Numero ?? ""
                , request.Complemento ?? ""
                , request.Bairro ?? ""
                , request.Municipio ?? "" 
                , UfConverter.Converter(request.Estado));

            DateTime.TryParse(request.Nascimento, out var dataNascimento);
            if (dataNascimento.AddYears(18).Date > DateTime.UtcNow.Date)
            {
                ModelState.AddModelError("Nascimento", "Você deve ser maior de 18 anos para se registrar.");
                return View("Index", request);
            }

            var cliente = await registro.ExecutarAsync();
            return Ok(new { message = "Registro API funcionando!" });
        }
    }
}
