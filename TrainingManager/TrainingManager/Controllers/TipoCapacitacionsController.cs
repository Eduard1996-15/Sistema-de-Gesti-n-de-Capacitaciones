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
    public class TipoCapacitacionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TipoCapacitacionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TipoCapacitacions
        public async Task<IActionResult> Index()
        {
            return View(await _context.TiposCapacitacion.ToListAsync());
        }

        // GET: TipoCapacitacions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoCapacitacion = await _context.TiposCapacitacion
                .FirstOrDefaultAsync(m => m.TipoCapacitacionID == id);
            if (tipoCapacitacion == null)
            {
                return NotFound();
            }

            return View(tipoCapacitacion);
        }

        // GET: TipoCapacitacions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TipoCapacitacions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TipoCapacitacionID,Nombre,Descripcion")] TipoCapacitacion tipoCapacitacion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tipoCapacitacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tipoCapacitacion);
        }

        // GET: TipoCapacitacions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoCapacitacion = await _context.TiposCapacitacion.FindAsync(id);
            if (tipoCapacitacion == null)
            {
                return NotFound();
            }
            return View(tipoCapacitacion);
        }

        // POST: TipoCapacitacions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TipoCapacitacionID,Nombre,Descripcion")] TipoCapacitacion tipoCapacitacion)
        {
            if (id != tipoCapacitacion.TipoCapacitacionID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoCapacitacion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoCapacitacionExists(tipoCapacitacion.TipoCapacitacionID))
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
            return View(tipoCapacitacion);
        }

        // GET: TipoCapacitacions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoCapacitacion = await _context.TiposCapacitacion
                .FirstOrDefaultAsync(m => m.TipoCapacitacionID == id);
            if (tipoCapacitacion == null)
            {
                return NotFound();
            }

            return View(tipoCapacitacion);
        }

        // POST: TipoCapacitacions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoCapacitacion = await _context.TiposCapacitacion.FindAsync(id);
            if (tipoCapacitacion != null)
            {
                _context.TiposCapacitacion.Remove(tipoCapacitacion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TipoCapacitacionExists(int id)
        {
            return _context.TiposCapacitacion.Any(e => e.TipoCapacitacionID == id);
        }
    }
}
