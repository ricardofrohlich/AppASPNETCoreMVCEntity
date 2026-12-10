using AppASPNETCoreMVCEntity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppASPNETCoreMVCEntity.Data.Configuration
{
    public class CategoriaConfiguration
        : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(
            EntityTypeBuilder<Categoria> b)
        {
            b.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(60);
            b.HasData(
                new Categoria { Id = 1, Nome = "Bebidas", Descricao = "Bebidas em geral" },
                new Categoria { Id = 2, Nome = "Limpeza", Descricao = "Materiais de limpeza" },
                new Categoria { Id = 3, Nome = "Padaria", Descricao = "Pães e bolos" });
        }
    }
}
