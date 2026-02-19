using ContainRs.Application.Repositories;
using ContainRs.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ContainRs.WebApp.Data;

public class AppDbContext : DbContext, IClienteRepository
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }

    public async Task<Cliente> AddAsync(Cliente cliente)
    {
        await Clientes.AddAsync(cliente);
        await SaveChangesAsync();
        return cliente;
    }

    public async Task<IEnumerable<Cliente>> GetAsync(Expression<Func<Cliente, bool>>? filtro = null)
    {
        IQueryable<Cliente> query = this.Clientes;
        if (filtro != null)
        {
            query = query.Where(filtro);
        }

        return await query.AsNoTracking().ToListAsync();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>()
        .HasKey(c => c.Id);

        modelBuilder.Entity<Cliente>()
            .Property(c => c.Nome).IsRequired();

        modelBuilder.Entity<Cliente>()
            .OwnsOne(c => c.Email, cfg =>
            {
                cfg.Property(e => e.Value)
                    .HasColumnName("Email")
                    .IsRequired();
            });
        
        modelBuilder.Entity<Cliente>()
            .OwnsOne(c => c.CPF, cfg =>
            {
                cfg.Property(cpf => cpf.Value)
                    .HasColumnName("CPF")
                    .IsRequired();
            });

        modelBuilder.Entity<Cliente>()
            .OwnsOne(c => c.Celular, cfg =>
            {
                cfg.Property(cel => cel.Value)
                    .HasColumnName("Celular");
            });

        modelBuilder.Entity<Cliente>()
            .OwnsOne(c => c.CEP, cfg =>
            {
                cfg.Property(cep => cep.Value)
                    .HasColumnName("CEP");
            });

        modelBuilder.Entity<Cliente>()
            .Property(c => c.Estado)
            .HasConversion<string>();
    }
}
