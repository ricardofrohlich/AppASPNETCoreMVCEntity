using AppASPNETCoreMVCEntity.Models;

namespace AppASPNETCoreMVCEntity.ViewModel
{
    public class ProdutoFiltroViewModel
    {
        public decimal? PrecoMin { get; set; }
        public decimal? PrecoMax { get; set; }
        public string? NomeCategoria { get; set; }
        public string? NomeProduto { get; set; }

        public List<Produto> Resultados { get; set; }
            = new();

    }
}
