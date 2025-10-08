using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManager.Data;
using TrainingManager.Domain.Entities;

namespace TrainingManager.Controllers
{
    public class FuncionariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FuncionariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Funcionarios
        public async Task<IActionResult> Index()
        {
            return View(await _context.Funcionarios.ToListAsync());
        }

        // GET: Funcionarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var funcionario = await _context.Funcionarios
                .FirstOrDefaultAsync(m => m.FuncionarioID == id);
            if (funcionario == null)
            {
                return NotFound();
            }

            return View(funcionario);
        }

        // GET: Funcionarios/Create
        public IActionResult Create()
        {

            ViewBag.CedulasExistentes = _context.Funcionarios.Select(f => f.Cedula).ToList();
            return View();
        }

        // POST: Funcionarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FuncionarioID,Cedula,Nombre,Apellido,Jerarquia,Dependencia,CorreoElectronico,Telefono,FechaIngreso,TieneEnsinare,FechacreacionSAIL,FechacreacionI2,FechacreacionGuardian,Observaciones,FechaCapacitacionSAIL,EstadoCapacitacionSAIL,FechaCapacitacionI2,EstadoCapacitacionI2,FechaCapacitacionGuardian,EstadoCapacitacionGuardian")] Funcionario funcionario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Add(funcionario);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException?.Message.Contains("IX_Funcionarios_Cedula") == true)
                {
                    ModelState.AddModelError("Cedula", "La cedula del usuario ya existe en el sistema.");
                    return View(funcionario);
                }
                throw;
            }
            return View(funcionario);
        }



        // GET: Funcionarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var funcionario = await _context.Funcionarios.FindAsync(id);
            if (funcionario == null)
            {
                return NotFound();
            }
            return View(funcionario);
        }

        // POST: Funcionarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FuncionarioID,Cedula,Nombre,Apellido,Jerarquia,Dependencia,CorreoElectronico,Telefono,FechaIngreso,TieneEnsinare,FechacreacionSAIL,FechacreacionI2,FechacreacionGuardian,Observaciones,FechaCapacitacionSAIL,EstadoCapacitacionSAIL,FechaCapacitacionI2,EstadoCapacitacionI2,FechaCapacitacionGuardian,EstadoCapacitacionGuardian")] Funcionario funcionario)
        {
            if (id != funcionario.FuncionarioID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(funcionario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FuncionarioExists(funcionario.FuncionarioID))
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
            return View(funcionario);
        }



        // GET: Funcionarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var funcionario = await _context.Funcionarios
                .FirstOrDefaultAsync(m => m.FuncionarioID == id);
            if (funcionario == null)
            {
                return NotFound();
            }

            return View(funcionario);
        }

        // POST: Funcionarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);
            if (funcionario != null)
            {
                _context.Funcionarios.Remove(funcionario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FuncionarioExists(int id)
        {
            return _context.Funcionarios.Any(e => e.FuncionarioID == id);
        }

        // Acción para mostrar la vista de importación GET
        [HttpGet]
        public IActionResult ImportarFuncionarios()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ImportarFuncionarios(IFormFile archivoExcel)
        {
            if (archivoExcel == null || archivoExcel.Length == 0)
            {
                ModelState.AddModelError("", "Por favor, seleccione un archivo Excel.");
                return View();
            }

            var funcionariosImportados = new List<Funcionario>();
            var errores = new List<string>();

            try
            {
                using (var stream = new MemoryStream())
                {
                    await archivoExcel.CopyToAsync(stream);

                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheets.First(); // Primera hoja

                        // Comenzar desde la segunda fila (asumiendo que la primera es el encabezado)
                        for (int row = 2; row <= worksheet.RowsUsed().Count(); row++)
                        {
                            try
                            {
                                var funcionario = new Funcionario
                                {
                                    Cedula = GetCellValueAsString(worksheet.Cell(row, 1)), // Cédula
                                    Nombre = GetCellValueAsString(worksheet.Cell(row, 2)), // Nombre
                                    Apellido = GetCellValueAsString(worksheet.Cell(row, 3)), // Apellido
                                    Jerarquia = GetCellValueAsString(worksheet.Cell(row, 4)), // Jerarquía
                                    Dependencia = GetCellValueAsString(worksheet.Cell(row, 5)), // Dependencia
                                    CorreoElectronico = GetCellValueAsString(worksheet.Cell(row, 6)), // Correo Electrónico

                                    // Conversión de Ensinare
                                    TieneEnsinare = GetCellValueAsString(worksheet.Cell(row, 7)).Trim().ToLower() == "si",

                                    // Conversión de fechas con manejo de nulos
                                    FechacreacionSAIL = TryParseDateOnly(GetCellValueAsString(worksheet.Cell(row, 8))),
                                    FechacreacionI2 = TryParseDateOnly(GetCellValueAsString(worksheet.Cell(row, 9))),
                                    FechacreacionGuardian = TryParseDateOnly(GetCellValueAsString(worksheet.Cell(row, 10))),

                                    Observaciones = GetCellValueAsString(worksheet.Cell(row, 11)) // Observaciones
                                    ,
                                    Telefono = GetCellValueAsString(worksheet.Cell(row, 12))
                                };

                                // Validaciones
                                if (string.IsNullOrEmpty(funcionario.Cedula))
                                {
                                    errores.Add($"Fila {row}: Cédula es obligatoria");
                                    continue;
                                }

                                // Validar si la cédula ya existe
                                if (_context.Funcionarios.Any(f => f.Cedula == funcionario.Cedula))
                                {
                                    errores.Add($"Fila {row}: Cédula {funcionario.Cedula} ya existe");
                                    continue;
                                }

                                funcionariosImportados.Add(funcionario);
                            }
                            catch (Exception ex)
                            {
                                errores.Add($"Fila {row}: Error al procesar - {ex.Message}");
                            }
                        }
                    }
                }

                // Guardar funcionarios válidos
                if (funcionariosImportados.Any())
                {
                    _context.Funcionarios.AddRange(funcionariosImportados);
                    await _context.SaveChangesAsync();
                }

                // Preparar mensaje de resultado
                ViewBag.Importados = funcionariosImportados.Count;
                ViewBag.Errores = errores;
                ViewBag.FuncionariosImportados = funcionariosImportados;

                return View("ResultadoImportacion");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al procesar el archivo: {ex.Message}");
                ViewBag.Errores = errores;
                return View("ResultadoImportacion");
            }
        }

        // Método de ayuda para obtener valor de celda como string
        private string GetCellValueAsString(IXLCell cell)
        {
            if (cell == null)
                return string.Empty;

            try
            {
                // Manejar diferentes tipos de valores de celda
                switch (cell.DataType)
                {
                    case XLDataType.Text:
                        return cell.Value.ToString().Trim();
                    case XLDataType.Number:
                        return cell.Value.ToString().Trim();
                    case XLDataType.DateTime:
                        return cell.GetDateTime().ToString("dd/MM/yyyy");
                    default:
                        return cell.Value.ToString()?.Trim() ?? string.Empty;
                }
            }
            catch
            {
                return cell.Value.ToString()?.Trim() ?? string.Empty;
            }
        }

        // Método de ayuda para parsear DateOnly
        private DateOnly? TryParseDateOnly(string dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString))
                return null;

            // Intentar parsear diferentes formatos
            string[] formats = {
        "dd/MM/yyyy",
        "MM/dd/yyyy",
        "yyyy-MM-dd",
        "d/M/yyyy",
        "M/d/yyyy",
        "dd-MM-yyyy",
        "MM-dd-yyyy"
    };

            // Intentar parsear como DateTime primero
            if (DateTime.TryParseExact(dateString, formats,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime parsedDate))
            {
                return DateOnly.FromDateTime(parsedDate);
            }

            // Si falla el parseo, intentar con conversión directa
            try
            {
                // Intentar convertir valor numérico (como número de serie de Excel)
                if (double.TryParse(dateString, out double excelSerialDate))
                {
                    DateTime convertedDate = DateTime.FromOADate(excelSerialDate);
                    return DateOnly.FromDateTime(convertedDate);
                }
            }
            catch { }

            // Si no se puede parsear, devolver null
            return null;
        }


        // Método para generar plantilla de importación
        public IActionResult DescargarPlantilla()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Funcionarios");

                // Encabezados
                worksheet.Cell(1, 1).Value = "Cédula";
                worksheet.Cell(1, 2).Value = "Nombre";
                worksheet.Cell(1, 3).Value = "Apellido";
                worksheet.Cell(1, 4).Value = "Jerarquía";
                worksheet.Cell(1, 5).Value = "Dependencia";
                worksheet.Cell(1, 6).Value = "Correo Electrónico";
                worksheet.Cell(1, 7).Value = "Tiene Ensinare (Si/No)";
                worksheet.Cell(1, 8).Value = "Fecha Creación SAIL";
                worksheet.Cell(1, 9).Value = "Fecha Creación I2";
                worksheet.Cell(1, 10).Value = "Fecha Creación Guardian";
                worksheet.Cell(1, 11).Value = "Observaciones";
                worksheet.Cell(1, 12).Value = "Telefono";

                // Formato de encabezados
                var headerRange = worksheet.Range(1, 1, 1, 11);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                // Ajustar ancho de columnas
                for (int i = 1; i <= 11; i++)
                {
                    worksheet.Column(i).AdjustToContents();
                }

                // Guardar en un MemoryStream
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Plantilla_Importacion_Funcionarios.xlsx"
                    );
                }
            }
        }

        public IActionResult ResultadoImportacion()
        {
            return View();
        }
    }
}
