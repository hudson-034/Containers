using ContainRs.Domain.Models.Entities;
using ContainRs.Domain.Models.ValuesObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContainRs.Data.Data.Configurations
{
    public class ClienteMapping : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Email)
                .IsRequired()
                .HasConversion(
                    email => email.ToString(),
                    value => new Email(value))
                .HasMaxLength(100);

            builder.Property(c => c.CPF)
                .IsRequired()
                .HasConversion(
                    cpf => cpf.ToString(),
                    value => new Cpf(value))
                .HasMaxLength(11);

            builder.Property(c => c.Celular)
                .HasConversion(
                    celular => celular.ToString(),
                    value => new Celular(value))
                .HasMaxLength(15);

            builder.Property(c => c.CEP)
                .HasConversion(
                    cep => cep.ToString(),
                    value => new Cep(value))
                .HasMaxLength(8);

            builder.Property(c => c.Estado)
                .HasConversion<string>();
        }
    }
}
