using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class FunctionsController : Controller
    {
        /*public IActionResult Index()
        {
            return View();
        }*/

        private readonly ApplicationDbContext _context;
        public FunctionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var listaCargos = await _context.Functions.ToListAsync();
            return View(listaCargos);
        }

        // GET: /Functions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Functions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Function cargos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cargos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cargos);
        }

        // GET: /Functions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var cargo = await _context.Functions.FindAsync(id);
            if (cargo == null) return NotFound();
            return View(cargo);
        }

        // POST: /Functions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Function cargos)
        {
            if (id != cargos.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(cargos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cargos);
        }

        // GET: /Functions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var cargo = await _context.Functions.FirstOrDefaultAsync(m => m.Id == id);
            if (cargo == null) return NotFound();
            return View(cargo);
        }
        // POST: /Functions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cargo = await _context.Functions.FindAsync(id);
            if (cargo != null)
            {
                _context.Functions.Remove(cargo);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Sobre()
        {
            return View();
        }
    }
}