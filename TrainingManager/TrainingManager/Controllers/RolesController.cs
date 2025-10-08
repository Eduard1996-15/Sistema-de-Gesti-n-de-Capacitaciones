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
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Roles
        public async Task<IActionResult> Index()
        {
            return View(await _context.Roles.ToListAsync());
        }

        // GET: Roles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rol = await _context.Roles
                .Include(r => r.Capacitaciones)
                .FirstOrDefaultAsync(m => m.RolID == id);

            if (rol == null)
            {
                return NotFound();
            }

            return View(rol);
        }

        // GET: Roles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Roles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Descripcion")] Rol rol)
        {
            // No incluimos RolID en el Bind ya que PostgreSQL lo generará automáticamente
            if (ModelState.IsValid)
            {
                _context.Add(rol);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Rol creado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(rol);
        }

        // GET: Roles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rol = await _context.Roles.FindAsync(id);
            if (rol == null)
            {
                return NotFound();
            }
            return View(rol);
        }

        // POST: Roles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RolID,Nombre,Descripcion")] Rol rol)
        {
            if (id != rol.RolID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rol);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Rol actualizado exitosamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RolExists(rol.RolID))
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
            return View(rol);
        }

        // GET: Roles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rol = await _context.Roles
                .FirstOrDefaultAsync(m => m.RolID == id);
            if (rol == null)
            {
                return NotFound();
            }

            // Verificar si hay capacitaciones relacionadas
            bool hasRelatedItems = await _context.Capacitaciones.AnyAsync(c => c.RolID == id);
            ViewData["HasRelatedItems"] = hasRelatedItems;

            return View(rol);
        }

        // POST: Roles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Verificar si hay capacitaciones relacionadas antes de eliminar
            bool hasRelatedItems = await _context.Capacitaciones.AnyAsync(c => c.RolID == id);

            if (hasRelatedItems)
            {
                var rol = await _context.Roles.FindAsync(id);
                ViewData["HasRelatedItems"] = true;
                TempData["ErrorMessage"] = "No se puede eliminar este rol porque tiene capacitaciones asociadas.";
                return View(rol);
            }

            var rolToDelete = await _context.Roles.FindAsync(id);
            if (rolToDelete != null)
            {
                _context.Roles.Remove(rolToDelete);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Rol eliminado exitosamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool RolExists(int id)
        {
            return _context.Roles.Any(e => e.RolID == id);
        }
    }
}
