using ContainRs.Application.Repositories;
using ContainRs.Domain.Models.Entities;
using ContainRs.Domain.Models.ValuesObjects;

namespace ContainRs.Application.UseCases
{
    public class ConsultarCliente
    {
        private readonly IClienteRepository _clienteRepository;
        public UnidadeFederativa? Estado { get; }

        public ConsultarCliente(UnidadeFederativa? estado, IClienteRepository clienteRepository) 
        {
            Estado = estado;
            _clienteRepository = clienteRepository;
        }

        public async Task<IEnumerable<Cliente>> ExecutarAsync()
        {
            if (Estado is not null)
            {
                return await _clienteRepository.GetAsync(c => c.Estado == Estado);
            }

            return await _clienteRepository.GetAsync();
        }
    }
}
