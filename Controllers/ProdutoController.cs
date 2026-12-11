
using AppASPNETCoreMVCEntity.Data;
using AppASPNETCoreMVCEntity.Models;
using AppASPNETCoreMVCEntity.Services;
using AppASPNETCoreMVCEntity.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class ProdutoController : Controller
{
    private readonly Contexto _context;
    private readonly IProdutoService _service;

    public ProdutoController(Contexto context, IProdutoService service)
    {
        _context = context;
        _service = service;
    }


    // GET: PRODUTOS
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        //ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
        return View(await _context.Produtos.Include(p => p.Categoria).ToListAsync());

    }

    // GET: PRODUTOS/Details/5
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var produto = await _context.Produtos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (produto == null)
        {
            return NotFound();
        }

        return View(produto);
    }

    // GET: PRODUTOS/Create
    public IActionResult Create()
    {
        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
        return View();
    }

    // POST: PRODUTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nome,Descricao,Preco,DataCadastro,CategoriaId")] Produto produto)
    {
        produto.DataCadastro = DateTime.Now;
        if (ModelState.IsValid)
        {
            _context.Add(produto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
        return View(produto);
    }

    // GET: PRODUTOS/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null)
        {
            return NotFound();
        }
        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
        return View(produto);
    }

    // POST: PRODUTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost, ActionName("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null)
            return NotFound();

        // só esses campos podem vir do formulário
        if (await TryUpdateModelAsync(produto, "",
                p => p.Nome, p => p.Descricao, p => p.Preco,
                p => p.CategoriaId))
        {
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["CategoriaId"] = new SelectList(
            _context.Categorias, "Id", "Nome", produto.CategoriaId);
        return View(produto);
    }
    [Authorize(Roles = "Admin")]
    // GET: PRODUTOS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var produto = await _context.Produtos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (produto == null)
        {
            return NotFound();
        }

        return View(produto);
    }

    // POST: PRODUTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto != null)
        {
            //_context.Produtos.Remove(produto);
            produto.DataExclusao = DateTime.Now;
            await _context.SaveChangesAsync();
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [AllowAnonymous]
    public async Task<IActionResult> Filtrar(
    ProdutoFiltroViewModel filtro)
    {
        filtro.Resultados =
            await _service.GetFilteredAsync(
                filtro.PrecoMin, filtro.PrecoMax,
                filtro.NomeCategoria, filtro.NomeProduto);

        return View(filtro);
    }
}
