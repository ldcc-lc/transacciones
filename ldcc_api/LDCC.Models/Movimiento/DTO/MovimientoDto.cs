namespace LDCC.Models.Movimiento.DTO;

public class MovimientoDto
{
    public int Id { get; set; }
    public int IdCuenta { get; set; }
    public DateTime FechaMovimiento { get; set; }
    public string TipoMovimiento { get; set; } = string.Empty;
    public decimal Importe { get; set; }
    public DateTime? FechaModificacion { get; set; }
}