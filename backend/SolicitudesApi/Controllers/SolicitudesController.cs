using Microsoft.AspNetCore.Mvc;
using SolicitudesApi.Models;

namespace SolicitudesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SolicitudesController : ControllerBase
{
    private static readonly List<SolicitudCredito> _solicitudes = new()
    {
        new SolicitudCredito {Id = 1, NombreSocio = "Ana Pérez", Monto = 5000m, PlazoMeses = 24, IngresosMensuales = 850.50m},
        new SolicitudCredito {Id = 2, NombreSocio = "Luis Mora", Monto = 5000m, PlazoMeses = 24, IngresosMensuales = 1200m},
        new SolicitudCredito {Id = 3, NombreSocio = "Carla Vera", Monto = 12000m, PlazoMeses = 24, IngresosMensuales = 900m},
        new SolicitudCredito {Id = 4, NombreSocio = "Pedro Sol", Monto = 3000m, PlazoMeses = 12, IngresosMensuales = 625m}
    };

    [HttpGet]
    public ActionResult<List<SolicitudCredito>> Listar()
    {
        return Ok(_solicitudes);
    }

    private static readonly object _candado = new();
    [HttpPost]
    public ActionResult<SolicitudCredito> Crear(SolicitudCredito nueva)
    {
        if (!nueva.EsApta())
        {
            ModelState.AddModelError(
                nameof(SolicitudCredito.Monto),
                $"La cuota estimada es {nueva.CalcularCuota():F2}, pero el tope permitido es {nueva.CalcularCuotaMaxima():F2}.");
            return ValidationProblem(ModelState);
        }

        lock (_candado)

        {
            int nuevoId = _solicitudes.Select(s => s.Id).DefaultIfEmpty(0).Max() + 1;
            nueva.Id = nuevoId;

            _solicitudes.Add(nueva);

        }

        return Created($"/api/solicitudes/{nueva.Id}", nueva);
    }
}