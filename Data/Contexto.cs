using AppASPNETCoreMVCEntity.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AppASPNETCoreMVCEntity.ViewModel;

namespace AppASPNETCoreMVCEntity.Data
{
    public class Contexto : IdentityDbContext//DbContext
    {
        public Contexto(DbContextOptions<Contexto> options) : base(options) { }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); //obrigatório quando usarmos o Identity
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(Contexto).Assembly); //aplica todas configuraçoes em uma linha
        }
        public DbSet<AppASPNETCoreMVCEntity.ViewModel.UsuarioViewModel> UsuarioViewModel { get; set; } = default!;
    }
}
