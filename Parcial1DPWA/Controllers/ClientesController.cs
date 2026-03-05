using Microsoft.AspNetCore.Mvc;
using Parcial1DPWA.Data;
using Parcial1DPWA.Models;
using Microsoft.EntityFrameworkCore;
namespace Parcial1DPWA.Controllers

{
    public class ClientesController : Controller
    {

        public readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return View(clientes);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Create(Cliente clientes)
        {
            if (!ModelState.IsValid) return View(clientes);
            _context.Clientes.Add(clientes);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var clientes = await _context.Clientes.FindAsync(id);
            if (clientes == null) return NotFound();

            return View(clientes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(int id, Cliente clientes)
        {
            if (id != clientes.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clientes);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Clientes.Any(e => e.Id == clientes.Id)) return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }
            return View(clientes);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var clientes = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);

            if (clientes == null) return NotFound();

            return View(clientes);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clientes = await _context.Clientes.FindAsync(id);

            if (clientes != null)
            {
                _context.Clientes.Remove(clientes);
                await _context.SaveChangesAsync();

            }
            return RedirectToAction(nameof(Index));
        }
    }
}
