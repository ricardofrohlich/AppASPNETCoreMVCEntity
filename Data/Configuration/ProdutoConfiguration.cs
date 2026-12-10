using AppASPNETCoreMVCEntity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppASPNETCoreMVCEntity.Data.Configuration
{
    public class ProdutoConfiguration
           : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> b)
        {
            b.HasQueryFilter(p => p.DataExclusao == null);
            b.Property(p => p.Nome)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("nome_produto");
            b.Property(p => p.Preco).HasPrecision(10, 2);
            b.HasData(
                new Produto
                {
                    Id = 1,
                    CategoriaId = 1,
                    Nome = "Suco de uva 1L",
                    Preco = 12.90m,
                    DataCadastro = new DateTime(2026, 3, 10)
                },
                new Produto
                {
                    Id = 2,
                    CategoriaId = 1,
                    Nome = "Água mineral 500ml",
                    Preco = 2.50m,
                    DataCadastro = new DateTime(2026, 3, 10)
                },
                new Produto
                {
                    Id = 3,
                    CategoriaId = 2,
                    Nome = "Detergente",
                    Preco = 3.20m,
                    DataCadastro = new DateTime(2026, 4, 2)
                },
                new Produto
                {
                    Id = 4,
                    CategoriaId = 3,
                    Nome = "Pão francês (kg)",
                    Preco = 18.00m,
                    DataCadastro = new DateTime(2026, 4, 2)
                });
        }
    }
}
