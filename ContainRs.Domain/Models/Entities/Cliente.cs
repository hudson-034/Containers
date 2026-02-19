using ContainRs.Domain.Models.ValuesObjects;

namespace ContainRs.Domain.Models.Entities;

public class Cliente
{
    private Cliente() { }

    public Cliente(string nome, Email email, Cpf cpf)
    {
        Nome = nome;
        Email = email;
        CPF = cpf;
    }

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
}
