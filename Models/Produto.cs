using System.ComponentModel.DataAnnotations;

namespace AppASPNETCoreMVCEntity.Models
{
    public class Produto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Informe o nome do produto")]
        public string Nome { get; set; }
        [Display(Name = "Descrição do produto")]
        public string? Descricao { get; set; }
        [Range(0.01, 99999, ErrorMessage = "O preço precisa ser maior que zero")]
        [Required(ErrorMessage = "Informe o o preço do produto")]
        [Display(Name = "Preço (R$)")]
        public decimal Preco { get; set; }
        [Display(Name = "Data de cadastro")]
        public DateTime DataCadastro { get; set; }
        public DateTime? DataExclusao { get; set; }
        public int? CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }

    }
}
       
