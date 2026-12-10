using AppASPNETCoreMVCEntity.Models;

namespace AppASPNETCoreMVCEntity.Services
{
    public interface IProdutoService
    {
        Task<List<Produto>> GetFilteredAsync(decimal? precoMin, decimal? precoMax,
    string? nomeCategoria, string? nomeProduto);
    }
}
