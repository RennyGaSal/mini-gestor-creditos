using System.ComponentModel.DataAnnotations;

namespace SolicitudesApi.Models;


public class SolicitudCredito
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Se requiere el Nombre del Socio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe contener 3 y 100 caracteres.")]
    public string NombreSocio { get; set; } = string.Empty;
    [Range(0.01, 1000000, ErrorMessage = "Los ingresos deben estar entre 0.01 y 1000000.")]
    public decimal IngresosMensuales { get; set; }
    [Range(100, 100000, ErrorMessage = "El monto debe estar entre 100 y 100000.")]
    public decimal Monto { get; set; }
    [Range(1, 120, ErrorMessage = "El plazo debe estar entre 1 y 120 meses.")]
    public int PlazoMeses { get; set; }


    // Regla de Negocio: la cuota mensual no debe exceder el 40% de los ingresos
    private const decimal PorcentajeMaximoCuota = 0.40m;

    public decimal CalcularCuota()
    {
        return Monto / PlazoMeses;
    }

    public decimal CalcularCuotaMaxima()
    {
        return IngresosMensuales * PorcentajeMaximoCuota;
    }

    public bool EsApta()
    {
        return CalcularCuota() <= CalcularCuotaMaxima();
    }
}