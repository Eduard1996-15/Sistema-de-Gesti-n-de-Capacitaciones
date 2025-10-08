using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using TrainingManager.Data;
using TrainingManager.Domain.Entities;
using TrainingManager.Application.Interfaces;
using TrainingManager.Application.DTOs;

namespace TrainingManager.Controllers
{
    public class CapacitacionesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICapacitacionService _capacitacionService;

        public CapacitacionesController(ApplicationDbContext context, ICapacitacionService capacitacionService)
        {
            _context = context;
            _capacitacionService = capacitacionService;
        }

        public async Task<IActionResult> Index()
        {
            // Obtener los tipos de capacitación para el filtro
            var tiposCapacitacion = await _context.TiposCapacitacion
                .Select(t => new SelectListItem
                {
                    Value = t.TipoCapacitacionID.ToString(),
                    Text = t.Nombre
                })
                .ToListAsync();

            // Asignar los tipos de capacitación al ViewBag
            ViewBag.TiposCapacitacion = tiposCapacitacion;

            // Usar el servicio para obtener las capacitaciones
            var capacitacionesDto = await _capacitacionService.GetAllCapacitacionesAsync();
            
            // Actualizar número de semana automáticamente
            await _capacitacionService.UpdateNumeroSemanaAutomaticamenteAsync();

            // En su método Index del controlador
            ViewBag.Capacitadores = new SelectList(_context.Capacitadores, "CapacitadorID", "Nombre");
            ViewBag.Roles = new SelectList(_context.Roles, "RolID", "Nombre");

            // Convertir DTOs a entidades para mantener compatibilidad con las vistas
            var capacitaciones = await _context.Capacitaciones
                .Include(c => c.Capacitador)
                .Include(c => c.CapacitacionesFuncionarios)
                    .ThenInclude(cf => cf.Funcionario)
                .Include(c => c.Modalidad)
                .Include(c => c.Rol)
                .Include(c => c.Solicitud)
                .Include(c => c.TipoCapacitacion)
                .ToListAsync();

            return View(capacitaciones);
        }

        // GET: Capacitaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var capacitacion = await _context.Capacitaciones
                .Include(c => c.Capacitador)
                .Include(c => c.CapacitacionesFuncionarios)
                    .ThenInclude(cf => cf.Funcionario)
                .Include(c => c.Modalidad)
                .Include(c => c.Rol)
                .Include(c => c.Solicitud)
                .Include(c => c.TipoCapacitacion)
                .FirstOrDefaultAsync(m => m.CapacitacionID == id);

            if (capacitacion == null)
            {
                return NotFound();
            }

            return View(capacitacion);
        }

        // GET: Capacitaciones/Create
        public IActionResult Create()
        {
            LoadViewBagsForCreateEdit();
            return View();
        }

        // POST: Capacitaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CapacitacionID,Titulo,SolicitudID,TipoCapacitacionID,CapacitadorID,RolID,ModalidadID,FechaInicio,FechaFinalizacion,NumeroSemana,Mes,DiasCursados,EsRecapacitacion,CantHoras,Estado, Observaciones")] Capacitacion capacitacion, int[] funcionarioIDs)
        {
            if (ModelState.IsValid)
            {
                // Usar el servicio para crear la capacitación
                var createDto = new CreateCapacitacionDto
                {
                    SolicitudID = capacitacion.SolicitudID,
                    TipoCapacitacionID = capacitacion.TipoCapacitacionID,
                    CapacitadorID = capacitacion.CapacitadorID,
                    RolID = capacitacion.RolID,
                    ModalidadID = capacitacion.ModalidadID,
                    Titulo = capacitacion.Titulo,
                    FechaInicio = capacitacion.FechaInicio,
                    FechaFinalizacion = capacitacion.FechaFinalizacion,
                    NumeroSemana = capacitacion.NumeroSemana,
                    Mes = capacitacion.Mes,
                    DiasCursados = capacitacion.DiasCursados,
                    EsRecapacitacion = capacitacion.EsRecapacitacion,
                    Estado = capacitacion.Estado,
                    CantHoras = capacitacion.CantHoras,
                    Observaciones = capacitacion.Observaciones,
                    FuncionarioIds = funcionarioIDs ?? Array.Empty<int>()
                };

                await _capacitacionService.CreateCapacitacionAsync(createDto);
                return RedirectToAction(nameof(Index));
            }

            // Recargar ViewBags cuando hay errores de validación
            LoadViewBagsForCreateEdit(capacitacion, funcionarioIDs);
            return View(capacitacion);
        }

        // GET: Capacitaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var capacitacion = await _context.Capacitaciones
               .Include(c => c.Capacitador)
               .Include(c => c.CapacitacionesFuncionarios)
                   .ThenInclude(cf => cf.Funcionario)
               .Include(c => c.Modalidad)
               .Include(c => c.Rol)
               .Include(c => c.Solicitud)
               .Include(c => c.TipoCapacitacion).FirstOrDefaultAsync(c => c.CapacitacionID == id);

            if (capacitacion == null)
            {
                return NotFound();
            }

            LoadViewBagsForCreateEdit(capacitacion);
            return View(capacitacion);
        }

        // POST: Capacitaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CapacitacionID,SolicitudID,Titulo, TipoCapacitacionID,CapacitadorID,RolID,ModalidadID,FechaInicio,FechaFinalizacion,NumeroSemana,Mes,DiasCursados,EsRecapacitacion,CantHoras,Estado,Observaciones")] Capacitacion capacitacion, int[] funcionarioIDs)
        {
            if (id != capacitacion.CapacitacionID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Usar el servicio para actualizar la capacitación
                    var updateDto = new CreateCapacitacionDto
                    {
                        SolicitudID = capacitacion.SolicitudID,
                        TipoCapacitacionID = capacitacion.TipoCapacitacionID,
                        CapacitadorID = capacitacion.CapacitadorID,
                        RolID = capacitacion.RolID,
                        ModalidadID = capacitacion.ModalidadID,
                        Titulo = capacitacion.Titulo,
                        FechaInicio = capacitacion.FechaInicio,
                        FechaFinalizacion = capacitacion.FechaFinalizacion,
                        NumeroSemana = capacitacion.NumeroSemana,
                        Mes = capacitacion.Mes,
                        DiasCursados = capacitacion.DiasCursados,
                        EsRecapacitacion = capacitacion.EsRecapacitacion,
                        Estado = capacitacion.Estado,
                        CantHoras = capacitacion.CantHoras,
                        Observaciones = capacitacion.Observaciones,
                        FuncionarioIds = funcionarioIDs ?? Array.Empty<int>()
                    };

                    await _capacitacionService.UpdateCapacitacionAsync(id, updateDto);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CapacitacionExists(capacitacion.CapacitacionID))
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

            // Recargar ViewBags cuando hay errores de validación
            LoadViewBagsForCreateEdit(capacitacion, funcionarioIDs);
            return View(capacitacion);
        }

        // GET: Capacitaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var capacitacion = await _context.Capacitaciones
                .Include(c => c.Capacitador)
                .Include(c => c.CapacitacionesFuncionarios)
                    .ThenInclude(cf => cf.Funcionario)
                .Include(c => c.Modalidad)
                .Include(c => c.Rol)
                .Include(c => c.Solicitud)
                .Include(c => c.TipoCapacitacion)
                .FirstOrDefaultAsync(m => m.CapacitacionID == id);

            if (capacitacion == null)
            {
                return NotFound();
            }

            return View(capacitacion);
        }

        // POST: Capacitaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _capacitacionService.DeleteCapacitacionAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Capacitaciones/Funcionarios/5
        public async Task<IActionResult> Funcionarios(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var capacitacion = await _context.Capacitaciones
                .Include(c => c.CapacitacionesFuncionarios)
                    .ThenInclude(cf => cf.Funcionario)
                .Include(c => c.TipoCapacitacion)
                .FirstOrDefaultAsync(c => c.CapacitacionID == id);

            if (capacitacion == null)
            {
                return NotFound();
            }

            ViewBag.CapacitacionTitulo = capacitacion.TipoCapacitacion?.Nombre ?? ("Capacitación " + capacitacion.CapacitacionID);
            ViewBag.CapacitacionID = capacitacion.CapacitacionID;
            var funcionarios = capacitacion.CapacitacionesFuncionarios
                .Select(cf => cf.Funcionario)
                .ToList();
            return View(funcionarios);
        }

        // GET: Capacitaciones/Importar
        public IActionResult Importar()
        {
            return View();
        }

        // POST: Capacitaciones/Importar - Mantener la funcionalidad original intacta
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Importar(IFormFile excelFile)
        {
            // Mantener exactamente la misma lógica de importación original
            using var stream = excelFile.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();
            var headerRow = worksheet.Row(1);
            Func<string, int> getCol = name => headerRow.Cells()
                .First(c => c.GetString().Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
                .Address.ColumnNumber;
            var rows = worksheet.RowsUsed().Skip(1);

            var capDict = _context.Capacitadores.ToDictionary(c => c.Nombre.ToLower(), c => c.CapacitadorID);
            var modDict = _context.Modalidades.ToDictionary(m => m.Nombre.ToLower(), m => m.ModalidadID);

            async Task<int?> GetOrCreateCapacitador(string nombre)
            {
                if (string.IsNullOrWhiteSpace(nombre)) return null;
                var key = nombre.Trim().ToLower();
                if (capDict.TryGetValue(key, out var existing)) return existing;
                var nuevo = new Capacitador { Nombre = nombre.Trim() };
                _context.Capacitadores.Add(nuevo);
                await _context.SaveChangesAsync();
                capDict[key] = nuevo.CapacitadorID;
                return nuevo.CapacitadorID;
            }

            Capacitacion BuildCap(IXLRow r, string tipo, bool isRecap)
            {
                string prefix = tipo;
                var fIniStr = r.Cell(getCol($"{prefix} Fecha de Inicio")).GetString().Trim();
                var fFinStr = r.Cell(getCol(isRecap ? "Fecha recapacitación" : $"{prefix} Fecha de culminación")).GetString().Trim();
                DateTime? fIni = string.IsNullOrEmpty(fIniStr) ? (DateTime?)null : DateTime.ParseExact(fIniStr, "dd/MM/yyyy", null);
                DateTime? fFin = string.IsNullOrEmpty(fFinStr) ? fIni : DateTime.ParseExact(fFinStr, "dd/MM/yyyy", null);
                string modCol = isRecap ? null : r.Cell(getCol($"{prefix} Presencial/Zoom")).GetString().Trim();
                string capName = r.Cell(getCol(isRecap ? "Capacitador" : $"{prefix} Capacitador")).GetString().Trim();
                int? semana = r.Cell(getCol("Numero de semana")).GetValue<int?>();
                string mes = r.Cell(getCol("Mes")).GetString().Trim();
                int? dias = isRecap ? null : r.Cell(getCol($"{prefix} Días cursados")).GetValue<int?>();
                int? tipoId = _context.TiposCapacitacion.FirstOrDefault(t => t.Nombre.Equals(tipo, StringComparison.OrdinalIgnoreCase))?.TipoCapacitacionID;
                
                var cap = new Capacitacion
                {
                    Titulo = isRecap ? $"Recapacitación {tipo}" : tipo,
                    TipoCapacitacionID = tipoId,
                    FechaInicio = fIni,
                    FechaFinalizacion = fFin,
                    NumeroSemana = semana,
                    Mes = mes,
                    DiasCursados = dias,
                    EsRecapacitacion = isRecap,
                    ModalidadID = isRecap ? null : modDict.TryGetValue(modCol?.ToLower() ?? "", out var mid) ? mid : null,
                    CapacitadorID = null
                };
                return cap;
            }

            var tipos = new List<(string nombre, bool recap)> {
                ("Sail", false), ("Guardian Web", false), ("IBMI2", false),
                ("Sail", true), ("Guardian Web", true), ("IBMI2", true)
            };

            foreach (var row in rows)
            {
                var ced = row.Cell(getCol("Cédula")).GetString().Trim();
                var funcionario = await _context.Funcionarios.FirstOrDefaultAsync(f => f.Cedula == ced);
                if (funcionario == null)
                {
                    funcionario = new Funcionario
                    {
                        Cedula = ced,
                        Nombre = row.Cell(getCol("Nombre")).GetString().Trim(),
                        Apellido = row.Cell(getCol("Apellido")).GetString().Trim(),
                        Jerarquia = row.Cell(getCol("Jerarquía")).GetString().Trim(),
                        Dependencia = row.Cell(getCol("Dependencia")).GetString().Trim(),
                        CorreoElectronico = row.Cell(getCol("Correo electrónico")).GetString().Trim(),
                        Telefono = row.Cell(getCol("Teléfono")).GetString().Trim(),
                        FechaIngreso = row.Cell(getCol("Fecha de Ingreso")).GetDateTime()
                    };
                    _context.Funcionarios.Add(funcionario);
                    await _context.SaveChangesAsync();
                }

                var informeSail = row.Cell(getCol("INFORME SAIL")).GetString().Trim();
                var informeGuardian = row.Cell(getCol("INFORME GUARDIAN")).GetString().Trim();
                var informeI2 = row.Cell(getCol("INFORME I 2")).GetString().Trim();
                var observaciones = string.Join("; ", new[] { informeSail, informeGuardian, informeI2 }.Where(s => !string.IsNullOrEmpty(s)));
                var solicitud = new Solicitud
                {
                    FuncionarioID = funcionario.FuncionarioID,
                    FechaSolicitud = DateTime.Now,
                    AsuntoCorreo = row.Cell(getCol("Solicita capacitación:")).GetString().Trim(),
                    Observaciones = observaciones
                };
                _context.Solicitudes.Add(solicitud);
                await _context.SaveChangesAsync();

                foreach (var (nombre, recap) in tipos)
                {
                    string cellCheck = recap ? "Recapacitación en " + nombre : nombre + " Fecha de Inicio";
                    if (!row.Cell(getCol(cellCheck)).IsEmpty())
                    {
                        var capObj = BuildCap(row, nombre, recap);
                        capObj.SolicitudID = solicitud.SolicitudID;
                        string capCol = recap ? "Capacitador" : nombre + " Capacitador";
                        capObj.CapacitadorID = await GetOrCreateCapacitador(row.Cell(getCol(capCol)).GetString());
                        _context.Capacitaciones.Add(capObj);
                        await _context.SaveChangesAsync();
                        _context.CapacitacionesFuncionarios.Add(new CapacitacionFuncionario 
                        { 
                            CapacitacionID = capObj.CapacitacionID, 
                            FuncionarioID = funcionario.FuncionarioID, 
                            FechaAsignacion = DateTime.UtcNow 
                        });
                        await _context.SaveChangesAsync();
                    }
                }

                var fechaCapCols = headerRow.Cells()
                    .Where(c => c.GetString().Trim().Equals("Fecha capacitación", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                foreach (var fechaHeaderCell in fechaCapCols)
                {
                    int colF = fechaHeaderCell.Address.ColumnNumber;
                    int colC = colF + 1;
                    int colT = colF + 2;
                    if (!row.Cell(colF).IsEmpty())
                    {
                        var fechaTaller = row.Cell(colF).GetDateTime();
                        var capNameT = row.Cell(colC).GetString().Trim();
                        _context.Talleres.Add(new Taller
                        {
                            FuncionarioID = funcionario.FuncionarioID,
                            FechaCapacitacion = fechaTaller,
                            CapacitadorID = await GetOrCreateCapacitador(capNameT),
                            Tema = row.Cell(colT).GetString().Trim()
                        });
                        await _context.SaveChangesAsync();
                    }
                }
            }

            TempData["SuccessMessage"] = "Importación completada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult ExportarCapacitaciones(List<int> capacitacionesIds)
        {
            var funcionarios = _context.CapacitacionesFuncionarios
                .Where(cf => capacitacionesIds.Contains(cf.CapacitacionID))
                .Select(cf => new
                {
                    NombreCapacitacion = cf.Capacitacion.Titulo,
                    FechaInicio = cf.Capacitacion.FechaInicio,
                    FechaFinalizacion = cf.Capacitacion.FechaFinalizacion,
                    FuncionarioID = cf.Funcionario.FuncionarioID,
                    Cedula = cf.Funcionario.Cedula,
                    NombreCompleto = $"{cf.Funcionario.Nombre} {cf.Funcionario.Apellido}",
                    Nombre = cf.Funcionario.Nombre,
                    Apellido = cf.Funcionario.Apellido,
                    Dependencia = cf.Funcionario.Dependencia,
                    Jerarquia = cf.Funcionario.Jerarquia,
                    CorreoElectronico = cf.Funcionario.CorreoElectronico,
                    Telefono = cf.Funcionario.Telefono,
                    FechaIngreso = cf.Funcionario.FechaIngreso,
                    TieneEnsinare = cf.Funcionario.TieneEnsinare == true ? "Si" : "No",
                    FechacreacionSAIL = cf.Funcionario.FechacreacionSAIL,
                    FechacreacionI2 = cf.Funcionario.FechacreacionI2,
                    FechacreacionGuardian = cf.Funcionario.FechacreacionGuardian
                })
                .ToList();

            return View(funcionarios);
        }

        // Método privado para evitar duplicación de código en la carga de ViewBags
        private void LoadViewBagsForCreateEdit(Capacitacion capacitacion = null, int[] funcionarioIDs = null)
        {
            ViewData["CapacitadorID"] = new SelectList(_context.Capacitadores, "CapacitadorID", "Nombre", capacitacion?.CapacitadorID);
            ViewData["ModalidadID"] = new SelectList(_context.Modalidades, "ModalidadID", "Nombre", capacitacion?.ModalidadID);
            ViewData["RolID"] = new SelectList(_context.Roles, "RolID", "Nombre", capacitacion?.RolID);
            ViewData["SolicitudID"] = new SelectList(_context.Solicitudes, "SolicitudID", "SolicitudID", capacitacion?.SolicitudID);
            ViewData["TipoCapacitacionID"] = new SelectList(_context.TiposCapacitacion, "TipoCapacitacionID", "Nombre", capacitacion?.TipoCapacitacionID);

            var funcionarios = _context.Funcionarios
                                .Select(f => new
                                {
                                    FuncionarioID = f.FuncionarioID,
                                    Nombre = f.Nombre + " - " + f.Cedula
                                }).ToList();
            
            if (funcionarios != null && funcionarios.Any())
            {
                ViewData["Funcionarios"] = new MultiSelectList(funcionarios, "FuncionarioID", "Nombre", funcionarioIDs);
            }
            else
            {
                ViewData["Funcionarios"] = new MultiSelectList(new List<SelectListItem>());
            }
        }

        private bool CapacitacionExists(int id)
        {
            return _context.Capacitaciones.Any(e => e.CapacitacionID == id);
        }
    }
}
