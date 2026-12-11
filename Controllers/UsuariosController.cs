using AppASPNETCoreMVCEntity.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppASPNETCoreMVCEntity.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsuariosController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsuariosController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            var usuariosIdentity = await _userManager.Users
                .OrderBy(u => u.UserName)
                .ToListAsync();

            var usuarios = new List<UsuarioViewModel>();

            foreach (var usuario in usuariosIdentity)
            {
                usuarios.Add(new UsuarioViewModel
                {
                    Id = usuario.Id,
                    Email = usuario.Email ?? "",
                    UserName = usuario.UserName ?? "",
                    PapeisSelecionados = (await _userManager
                        .GetRolesAsync(usuario)).ToList()
                });
            }

            return View(usuarios);
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return NotFound();

            var model = new UsuarioViewModel
            {
                Id = usuario.Id,
                Email = usuario.Email ?? "",
                UserName = usuario.UserName ?? "",
                PapeisSelecionados = (await _userManager
                    .GetRolesAsync(usuario)).ToList()
            };

            return View(model);
        }

        // GET: Usuarios/Create
        public async Task<IActionResult> Create()
        {
            var model = new UsuarioViewModel();

            await CarregarPapeis(model);

            return View(model);
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            UsuarioViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Senha))
            {
                ModelState.AddModelError(
                    nameof(model.Senha), "Informe a senha.");
            }

            await CarregarPapeis(model);

            var papeisValidos = await ValidarPapeis(model.PapeisSelecionados);

            if (papeisValidos == null)
            {
                ModelState.AddModelError(
                    "", "Um ou mais papéis selecionados são inválidos.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var usuario = new IdentityUser
            {
                UserName = model.UserName,
                Email = model.Email
            };

            var resultado = await _userManager.CreateAsync(
                usuario, model.Senha);

            if (!resultado.Succeeded)
            {
                AdicionarErros(resultado);
                return View(model);
            }

            if (papeisValidos!.Any())
            {
                var resultadoPapeis = await _userManager.AddToRolesAsync(
                    usuario, papeisValidos);

                if (!resultadoPapeis.Succeeded)
                {
                    // Remove o usuário caso não consiga atribuir os papéis.
                    await _userManager.DeleteAsync(usuario);

                    AdicionarErros(resultadoPapeis);
                    return View(model);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return NotFound();

            var model = new UsuarioViewModel
            {
                Id = usuario.Id,
                Email = usuario.Email ?? "",
                UserName = usuario.UserName ?? "",
                PapeisSelecionados = (await _userManager
                    .GetRolesAsync(usuario)).ToList()
            };

            await CarregarPapeis(model);

            return View(model);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id, UsuarioViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return NotFound();

            await CarregarPapeis(model);

            var papeisValidos = await ValidarPapeis(model.PapeisSelecionados);

            if (papeisValidos == null)
            {
                ModelState.AddModelError(
                    "", "Um ou mais papéis selecionados são inválidos.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var papeisAtuais = await _userManager.GetRolesAsync(usuario);

            // Não permite retirar o papel Admin do último administrador.
            bool estaRemovendoAdmin =
                papeisAtuais.Contains("Admin") &&
                !papeisValidos!.Contains("Admin");

            if (estaRemovendoAdmin && await QuantidadeAdmins() <= 1)
            {
                ModelState.AddModelError(
                    "", "Não é possível remover o papel Admin do último administrador.");

                return View(model);
            }

            bool emailAlterado = usuario.Email != model.Email;

            usuario.Email = model.Email;
            usuario.UserName = model.UserName;

            if (emailAlterado)
                usuario.EmailConfirmed = false;

            var resultado = await _userManager.UpdateAsync(usuario);

            if (!resultado.Succeeded)
            {
                AdicionarErros(resultado);
                return View(model);
            }

            var resultadoRemocao = await _userManager.RemoveFromRolesAsync(
                usuario, papeisAtuais);

            if (!resultadoRemocao.Succeeded)
            {
                AdicionarErros(resultadoRemocao);
                return View(model);
            }

            var resultadoAdicao = await _userManager.AddToRolesAsync(
                usuario, papeisValidos!);

            if (!resultadoAdicao.Succeeded)
            {
                AdicionarErros(resultadoAdicao);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return NotFound();

            var model = new UsuarioViewModel
            {
                Id = usuario.Id,
                Email = usuario.Email ?? "",
                UserName = usuario.UserName ?? "",
                PapeisSelecionados = (await _userManager
                    .GetRolesAsync(usuario)).ToList()
            };

            return View(model);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return NotFound();

            // Impede que o administrador exclua a própria conta.
            var usuarioLogado = await _userManager.GetUserAsync(User);

            if (usuarioLogado?.Id == usuario.Id)
            {
                TempData["Erro"] = "Você não pode excluir sua própria conta.";
                return RedirectToAction(nameof(Index));
            }

            var papeis = await _userManager.GetRolesAsync(usuario);

            if (papeis.Contains("Admin") && await QuantidadeAdmins() <= 1)
            {
                TempData["Erro"] =
                    "Não é possível excluir o último administrador.";

                return RedirectToAction(nameof(Index));
            }

            var resultado = await _userManager.DeleteAsync(usuario);

            if (resultado.Succeeded)
                return RedirectToAction(nameof(Index));

            TempData["Erro"] = string.Join(
                "; ", resultado.Errors.Select(e => e.Description));

            return RedirectToAction(nameof(Index));
        }

        // Carrega os papéis cadastrados no Identity.
        private async Task CarregarPapeis(UsuarioViewModel model)
        {
            model.PapeisDisponiveis = await _roleManager.Roles
                .Where(r => r.Name != null)
                .Select(r => r.Name!)
                .OrderBy(r => r)
                .ToListAsync();
        }

        // Confere se todos os papéis enviados existem.
        private async Task<List<string>?> ValidarPapeis(
            List<string>? papeisSelecionados)
        {
            var selecionados = (papeisSelecionados ?? new List<string>())
                .Distinct()
                .ToList();

            var disponiveis = await _roleManager.Roles
                .Where(r => r.Name != null)
                .Select(r => r.Name!)
                .ToListAsync();

            if (selecionados.Any(p => !disponiveis.Contains(p)))
                return null;

            return selecionados;
        }

        private async Task<int> QuantidadeAdmins()
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            return admins.Count;
        }

        private void AdicionarErros(IdentityResult resultado)
        {
            foreach (var erro in resultado.Errors)
                ModelState.AddModelError("", erro.Description);
        }
    }
}