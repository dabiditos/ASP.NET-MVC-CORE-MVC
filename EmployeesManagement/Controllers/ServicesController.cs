using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class ServicesController : Controller
    {
        /*public IActionResult Index()
        {
            return View();
        }*/

        private readonly ApplicationDbContext _context;
        public ServicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var listaServicos = await _context.Services.ToListAsync();
            return View(listaServicos);
        }

        // GET: /Services/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Services/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service servicos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(servicos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servicos);
        }

        // GET: /Services/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var servicos = await _context.Services.FindAsync(id);
            if (servicos == null) return NotFound();
            return View(servicos);
        }

        // POST: /Services/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Service servicos)
        {
            if (id != servicos.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(servicos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servicos);
        }

        // GET: /Services/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var servicos = await _context.Services.FirstOrDefaultAsync(m => m.Id == id);
            if (servicos == null) return NotFound();
            return View(servicos);
        }
        // POST: /Service/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servicos = await _context.Services.FindAsync(id);
            if (servicos != null)
            {
                _context.Services.Remove(servicos);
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