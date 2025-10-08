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
    public class TalleresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TalleresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Talleres
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Talleres.Include(t => t.Capacitador).Include(t => t.Funcionario);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Talleres/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taller = await _context.Talleres
                .Include(t => t.Capacitador)
                .Include(t => t.Funcionario)
                .FirstOrDefaultAsync(m => m.TallerID == id);
            if (taller == null)
            {
                return NotFound();
            }

            return View(taller);
        }

        // GET: Talleres/Create
        public IActionResult Create()
        {
            ViewData["CapacitadorID"] = new SelectList(_context.Capacitadores, "CapacitadorID", "Nombre");
            ViewData["FuncionarioID"] = new SelectList(_context.Funcionarios, "FuncionarioID", "Apellido");
            return View();
        }

        // POST: Talleres/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TallerID,FuncionarioID,FechaCapacitacion,CapacitadorID,Tema")] Taller taller)
        {
            if (ModelState.IsValid)
            {
                if (taller.FechaCapacitacion.HasValue)
                {
                    taller.FechaCapacitacion = DateTime.SpecifyKind(taller.FechaCapacitacion.Value.Date, DateTimeKind.Utc);
                }
                _context.Add(taller);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CapacitadorID"] = new SelectList(_context.Capacitadores, "CapacitadorID", "Nombre", taller.CapacitadorID);
            ViewData["FuncionarioID"] = new SelectList(_context.Funcionarios, "FuncionarioID", "Apellido", taller.FuncionarioID);
            return View(taller);
        }

        // GET: Talleres/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taller = await _context.Talleres.FindAsync(id);
            if (taller == null)
            {
                return NotFound();
            }
            ViewData["CapacitadorID"] = new SelectList(_context.Capacitadores, "CapacitadorID", "Nombre", taller.CapacitadorID);
            ViewData["FuncionarioID"] = new SelectList(_context.Funcionarios, "FuncionarioID", "Apellido", taller.FuncionarioID);
            return View(taller);
        }

        // POST: Talleres/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TallerID,FuncionarioID,FechaCapacitacion,CapacitadorID,Tema")] Taller taller)
        {
            if (id != taller.TallerID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (taller.FechaCapacitacion.HasValue)
                    {
                        taller.FechaCapacitacion = DateTime.SpecifyKind(taller.FechaCapacitacion.Value.Date, DateTimeKind.Utc);
                    }
                    _context.Update(taller);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TallerExists(taller.TallerID))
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
            ViewData["CapacitadorID"] = new SelectList(_context.Capacitadores, "CapacitadorID", "Nombre", taller.CapacitadorID);
            ViewData["FuncionarioID"] = new SelectList(_context.Funcionarios, "FuncionarioID", "Apellido", taller.FuncionarioID);
            return View(taller);
        }

        // GET: Talleres/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taller = await _context.Talleres
                .Include(t => t.Capacitador)
                .Include(t => t.Funcionario)
                .FirstOrDefaultAsync(m => m.TallerID == id);
            if (taller == null)
            {
                return NotFound();
            }

            return View(taller);
        }

        // POST: Talleres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var taller = await _context.Talleres.FindAsync(id);
            if (taller != null)
            {
                _context.Talleres.Remove(taller);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TallerExists(int id)
        {
            return _context.Talleres.Any(e => e.TallerID == id);
        }
    }
}
