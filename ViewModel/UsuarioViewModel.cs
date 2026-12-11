using System.ComponentModel.DataAnnotations;

namespace AppASPNETCoreMVCEntity.ViewModel
{
    public class UsuarioViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nome de usuário")]
        public string UserName { get; set; } = string.Empty;

        public string Senha { get; set; } = string.Empty;

        public List<string> PapeisSelecionados { get; set; } = new();

        public List<string> PapeisDisponiveis { get; set; } = new();
    }
}