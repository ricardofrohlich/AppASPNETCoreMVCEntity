using AppASPNETCoreMVCEntity.Data;
using AppASPNETCoreMVCEntity.Models;
using Microsoft.EntityFrameworkCore;

namespace AppASPNETCoreMVCEntity.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly Contexto _context;

        public CategoriaService(Contexto context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> GetAllAsync()
        {
            return await _context.Categorias
                .Include(c => c.Produtos)
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }

        public async Task<Categoria?> GetByNomeAsync(string nome)
        {
            return await _context.Categorias.Include(c => c.Produtos.OrderBy(p => p.Nome))
                .FirstOrDefaultAsync(c => EF.Functions.Collate(c.Nome, "NOCASE") == nome);


        }
    }
}
