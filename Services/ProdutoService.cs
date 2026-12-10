using AppASPNETCoreMVCEntity.Data;
using AppASPNETCoreMVCEntity.Models;
using Microsoft.EntityFrameworkCore;

namespace AppASPNETCoreMVCEntity.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly Contexto _context;

        public ProdutoService(Contexto context)
        {
            _context = context;
        }

        public async Task<List<Produto>> GetFilteredAsync(
            decimal? precoMin, decimal? precoMax,
            string? nomeCategoria, string? nomeProduto)
        {
            IQueryable<Produto> query = _context.Produtos
        .Include(p => p.Categoria);

            if (precoMin.HasValue)
                query = query.Where(p => p.Preco >= precoMin);
            if (precoMax.HasValue)
                query = query.Where(p => p.Preco <= precoMax);
            if (!string.IsNullOrWhiteSpace(nomeCategoria))
                query = query.Where(p => EF.Functions.Like(
                    p.Categoria!.Nome, $"%{nomeCategoria}%"));
            if (!string.IsNullOrWhiteSpace(nomeProduto))
                query = query.Where(p => EF.Functions.Like(
                    p.Nome, $"%{nomeProduto}%"));

            return await query.OrderBy(p => p.Nome).ToListAsync();

        }
    }
}
