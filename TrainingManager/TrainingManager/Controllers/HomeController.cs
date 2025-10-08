using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TrainingManager.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TrainingManager.Data;

namespace TrainingManager.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
     private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public async Task<IActionResult> Index(int year = 0, DateTime? startDate = null, DateTime? endDate = null)
    {
        // Convertir fechas a UTC
        if (startDate.HasValue)
        {
            startDate = DateTime.SpecifyKind(startDate.Value, DateTimeKind.Utc);
        }

        if (endDate.HasValue)
        {
            endDate = DateTime.SpecifyKind(endDate.Value, DateTimeKind.Utc);
        }
        var dbContext = HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();

        // Configurar fechas de filtro
        if (year == 0)
            year = DateTime.Now.Year;

        var start = startDate ?? new DateTime(year, 1, 1);
        var end = endDate ?? new DateTime(year, 12, 31);

        // Obtener datos básicos del dashboard
        var viewModel = new DashboardViewModel
        {
            // Configuración de filtros
            SelectedYear = year,
            StartDate = start,
            EndDate = end,

            // Datos existentes
            TotalFuncionarios = await dbContext.Funcionarios.CountAsync(),
            TotalCapacitadores = await dbContext.Capacitadores.CountAsync(),
            TotalCapacitaciones = await dbContext.Capacitaciones.CountAsync(),
            CapacitacionesPorMes = await dbContext.Capacitaciones
                .Where(c => c.FechaInicio.Value.Year == year)
                .GroupBy(c => c.FechaInicio.Value.Month)
                .Select(g => new { Mes = g.Key, Total = g.Count() })
                .ToDictionaryAsync(x => x.Mes, x => x.Total),
            TiposCapacitacion = await dbContext.TiposCapacitacion.Select(t => new TipoCapacitacionStats
            {
                Nombre = t.Nombre,
                Total = dbContext.Capacitaciones.Count(c => c.TipoCapacitacionID == t.TipoCapacitacionID)
            })
                .ToListAsync(),

            // Nuevas propiedades para capacitaciones anuales

            TotalHorasCapacitacion = (int)await dbContext.Capacitaciones
                .Where(c => c.FechaInicio >= start && c.FechaInicio <= end)
                .SumAsync(c => c.CantHoras ?? 0)

        };

        // Definir los tipos base de capacitación
        var tiposBaseCapacitacion = new List<string> {
        "SAIL", "GUARDIAN WEB", "GUARDIAN", "IBMI2", "TALLERES", "SEPTIER"
    };

        // Generar la lista completa de tipos (normales y recapacitaciones)
        viewModel.TiposCapacitacionAnual = new List<string>();
        foreach (var tipo in tiposBaseCapacitacion)
        {
            viewModel.TiposCapacitacionAnual.Add(tipo); // Tipo normal
            viewModel.TiposCapacitacionAnual.Add("RE CAP " + tipo); // Tipo recapacitación
        }

        // Inicializar datos mensuales para el año seleccionado
        viewModel.DatosCapacitacionAnual = new List<DatosMensualesCapacitacion>();
        for (int mes = 1; mes <= 12; mes++)
        {
            var datosMes = new DatosMensualesCapacitacion
            {
                Mes = mes,
                NombreMes = new DateTime(year, mes, 1).ToString("MMMM", new System.Globalization.CultureInfo("es-ES")).ToUpper(),
                CapacitacionesPorTipo = new Dictionary<string, int>(),
                Total = 0
            };

            // Inicializar todos los tipos con valor 0
            foreach (var tipo in viewModel.TiposCapacitacionAnual)
            {
                datosMes.CapacitacionesPorTipo[tipo] = 0;
            }

            viewModel.DatosCapacitacionAnual.Add(datosMes);
        }

        // Inicializar totales por tipo de capacitación
        viewModel.TotalesCapacitacionAnualPorTipo = new Dictionary<string, int>();
        foreach (var tipo in viewModel.TiposCapacitacionAnual)
        {
            viewModel.TotalesCapacitacionAnualPorTipo[tipo] = 0;
        }

        // Inicializar totales para capacitaciones regulares y recapacitaciones
        viewModel.TotalCapacitacionesRegulares = 0;
        viewModel.TotalRecapacitaciones = 0;
        viewModel.TotalCapacitacionesAnual = 0;

        // Obtener datos de capacitaciones para el período seleccionado
        var capacitaciones = await dbContext.Capacitaciones
            .Include(c => c.TipoCapacitacion)
            .Where(c => c.FechaInicio >= start && c.FechaInicio <= end)
            .ToListAsync();

        // Procesar capacitaciones y agruparlas por mes y tipo
        foreach (var capacitacion in capacitaciones)
        {
            if (!capacitacion.FechaInicio.HasValue || capacitacion.TipoCapacitacion == null)
                continue;

            int mes = capacitacion.FechaInicio.Value.Month;

            // Normalizar el nombre del tipo de capacitación para hacer la comparación más robusta
            string tipoBase = capacitacion.TipoCapacitacion.Nombre.Trim().ToUpper();

            // Determinar el tipo base correspondiente de nuestra lista
            string tipoBaseEncontrado = null;
            foreach (var tipo in tiposBaseCapacitacion)
            {
                // Verificar si el tipo de la capacitación contiene el tipo base
                if (tipoBase.Contains(tipo) || tipo.Contains(tipoBase))
                {
                    tipoBaseEncontrado = tipo;
                    break;
                }
            }

            // Si no encontramos un tipo base correspondiente, continuamos con la siguiente capacitación
            if (tipoBaseEncontrado == null)
                continue;

            // Determinar si es una recapacitación y formar el nombre completo del tipo
            string tipoCompleto = capacitacion.EsRecapacitacion
                ? "RE CAP " + tipoBaseEncontrado
                : tipoBaseEncontrado;

            // Actualizar datos mensuales
            var datosMes = viewModel.DatosCapacitacionAnual.First(d => d.Mes == mes);
            datosMes.CapacitacionesPorTipo[tipoCompleto]++;
            datosMes.Total++;

            // Actualizar totales por tipo
            viewModel.TotalesCapacitacionAnualPorTipo[tipoCompleto]++;

            // Actualizar totales por categoría
            if (capacitacion.EsRecapacitacion)
            {
                viewModel.TotalRecapacitaciones++;
            }
            else
            {
                viewModel.TotalCapacitacionesRegulares++;
            }

            viewModel.TotalCapacitacionesAnual++;
        }

        return View(viewModel);
    }




    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}