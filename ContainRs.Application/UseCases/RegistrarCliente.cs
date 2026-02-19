using ContainRs.Application.Repositories;
using ContainRs.Domain.Models.Entities;
using ContainRs.Domain.Models.ValuesObjects;

namespace ContainRs.Application.UseCases
{
    public class RegistrarCliente
    {
        private readonly IClienteRepository _repository;

        public Guid Id { get; set; }
        public string Nome { get; private set; }
        public Email Email { get; private set; }
        public Cpf CPF { get; private set; }
        public Celular? Celular { get; set; }
        public Cep? CEP { get; set; }
        public string? Rua { get; set; }
        public string? Numero { get; set; }
        public string? Complemento { get; set; }
        public string? Bairro { get; set; }
        public string? Municipio { get; set; }
        public string? Cidade { get; set; }
        public UnidadeFederativa? Estado { get; set; }

        public RegistrarCliente(
            IClienteRepository repository
            , string nome
            , Email email
            , Cpf cpf
            , Celular celular
            , Cep cep
            , string rua
            , string numero
            , string complemento
            , string bairro
            , string municipio
            , UnidadeFederativa? estado)
        {
            _repository = repository;

            Nome = nome;
            Email = email;
            CPF = cpf;
            Celular = celular;
            CEP = cep;
            Rua = rua;
            Numero = numero;
            Complemento = complemento;
            Bairro = bairro;
            Municipio = municipio;
            Estado = estado;
        }

        public async Task<Cliente> ExecutarAsync()
        {
            var cliente = new Cliente(Nome, Email, CPF)
            {
                Celular = Celular,
                CEP = CEP,
                Rua = Rua,
                Numero = Numero,
                Complemento = Complemento,
                Bairro = Bairro,
                Municipio = Municipio,
                Estado = Estado
            };

            await _repository.AddAsync(cliente);
            return cliente;
        }
    }
}
