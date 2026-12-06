namespace LDCC.Models.Movimiento.DTO;

public class TransferenciaResponse
{
    public int IdCuentaOrigen { get; set; }
    public int IdCuentaDestino { get; set; }
    public decimal Importe { get; set; }


    public required MovimientoDto MovimientoRetiro { get; init; }
    public required MovimientoDto MovimientoDeposito { get; init; }
}