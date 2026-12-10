
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppASPNETCoreMVCEntity.Models;
using AppASPNETCoreMVCEntity.Data;
using AppASPNETCoreMVCEntity.Services;
using Microsoft.AspNetCore.Authorization;

[Authorize]
public class CategoriaController : Controller
{
    private readonly Contexto _context;
    private readonly ICategoriaService _service;

    public CategoriaController(Contexto context, ICategoriaService service)
    {
        _context = context;
        _service = service;
    }

    // GET: CATEGORIAS
    public async Task<IActionResult> Index()
    {
        //return View(await _context.Categorias.ToListAsync());
        return View(await _service.GetAllAsync());
    }

    // GET: CATEGORIAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var categoria = await _context.Categorias
            .Include(c => c.Produtos)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (categoria == null)
        {
            return NotFound();
        }

        return View(categoria);
    }

    // GET: CATEGORIAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CATEGORIAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nome,Descricao,Produtos")] Categoria categoria)
    {
        if (ModelState.IsValid)
        {
            _context.Add(categoria);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(categoria);
    }

    // GET: CATEGORIAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null)
        {
            return NotFound();
        }
        return View(categoria);
    }

    // POST: CATEGORIAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nome,Descricao,Produtos")] Categoria categoria)
    {
        if (id != categoria.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(categoria);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoriaExists(categoria.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(categoria);
    }

    // GET: CATEGORIAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var categoria = await _context.Categorias
            .FirstOrDefaultAsync(m => m.Id == id);
        if (categoria == null)
        {
            return NotFound();
        }

        return View(categoria);
    }

    // POST: CATEGORIAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (await _context.Produtos.AnyAsync(p => p.CategoriaId == id))
        {
            TempData["Erro"] = "Essa categoria tem produtos atribuidos e não pode ser excluida!";
            return RedirectToAction(nameof(Delete), new { id });
        }
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria != null)
        {
            _context.Categorias.Remove(categoria);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    [Route("categorias/{nome}/produtos")]
    public async Task<IActionResult> PorNome(string nome)
    {
        var categoria = await _service.GetByNomeAsync(nome);
        if (categoria == null)
            return NotFound();

        return View(categoria);  // Views/Categorias/PorNome
    }



    private bool CategoriaExists(int? id)
    {
        return _context.Categorias.Any(e => e.Id == id);
    }
}
