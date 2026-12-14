namespace LDCC.Models.Movimiento.Entity;

public class Movimiento
{
    public int Id { get; set; }
    public int IdCuenta { get; set; }
    public DateTime FechaMovimiento { get; set; }
    public char TipoMovimiento { get; set;}
    public decimal Importe { get; set; }
    public DateTime? FechaModificacion { get; set; }
}