using AppASPNETCoreMVCEntity.Models;

namespace AppASPNETCoreMVCEntity.Services
{
    public interface ICategoriaService
    {
        Task<List<Categoria>> GetAllAsync();
        Task<Categoria?> GetByNomeAsync(string nome);
    }
}
