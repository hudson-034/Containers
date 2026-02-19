using ContainRs.Application.Repositories;
using ContainRs.Application.UseCases;
using ContainRs.Domain.Models.ValuesObjects;
using ContainRs.WebApp.Data;
using ContainRs.WebApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ContainRs.WebApp.Controllers;

public class RegistroController : Controller
{
    private readonly IClienteRepository _repository;

    public RegistroController(IClienteRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Sucesso() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAsync(RegistroViewModel form)
    {
        if (!ModelState.IsValid) return View("Index", form);

        var registro = new RegistrarCliente(
            _repository
            , form.Nome
            , new Email(form.Email)
            , new Cpf(form.CPF)
            , new Celular(form.Celular ?? "")
            , new Cep(form.CEP ?? "")
            , form.Rua ?? ""
            , form.Numero ?? ""
            , form.Complemento ?? ""
            , form.Bairro ?? ""
            , form.Municipio ?? ""
            , UfConverter.Converter(form.Estado));

        DateTime.TryParse(form.Nascimento, out DateTime dataNascimento);
        if (dataNascimento.AddYears(18).Date > DateTime.UtcNow.Date)
        {
            ModelState.AddModelError("Nascimento", "Você deve ser maior de 18 anos para se registrar.");
            return View("Index", form);
        }
        
        var cliente = await registro.ExecutarAsync();
        return RedirectToAction("Sucesso");
    }
}
