using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManager.Data;
using TrainingManager.Domain.Entities;

namespace TrainingManager.Controllers
{
    public class CapacitadoresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CapacitadoresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Capacitadores
        public async Task<IActionResult> Index()
        {
            return View(await _context.Capacitadores.ToListAsync());
        }

        // GET: Capacitadores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var capacitador = await _context.Capacitadores
                .FirstOrDefaultAsync(m => m.CapacitadorID == id);
            if (capacitador == null)
            {
                return NotFound();
            }

            return View(capacitador);
        }

        // GET: Capacitadores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Capacitadores/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CapacitadorID,Nombre,Activo")] Capacitador capacitador)
        {
            if (ModelState.IsValid)
            {
                _context.Add(capacitador);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(capacitador);
        }

        // GET: Capacitadores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var capacitador = await _context.Capacitadores.FindAsync(id);
            if (capacitador == null)
            {
                return NotFound();
            }
            return View(capacitador);
        }

        // POST: Capacitadores/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CapacitadorID,Nombre,Activo")] Capacitador capacitador)
        {
            if (id != capacitador.CapacitadorID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(capacitador);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CapacitadorExists(capacitador.CapacitadorID))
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
            return View(capacitador);
        }

        // GET: Capacitadores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var capacitador = await _context.Capacitadores
                .FirstOrDefaultAsync(m => m.CapacitadorID == id);
            if (capacitador == null)
            {
                return NotFound();
            }

            return View(capacitador);
        }

        // POST: Capacitadores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var capacitador = await _context.Capacitadores.FindAsync(id);
            if (capacitador != null)
            {
                _context.Capacitadores.Remove(capacitador);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CapacitadorExists(int id)
        {
            return _context.Capacitadores.Any(e => e.CapacitadorID == id);
        }
    }
}
