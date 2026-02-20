using ContainRs.Application.Repositories;
using ContainRs.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ContainRs.Data.Data.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Cliente> AddAsync(Cliente cliente)
        {
            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<IEnumerable<Cliente>> GetAsync(Expression<Func<Cliente, bool>>? filtro = null)
        {
            IQueryable<Cliente> query = _context.Clientes;
            if (filtro != null)
            {
                query = query.Where(filtro);
            }

            return await query.AsNoTracking().ToListAsync();
        }
    }
}
