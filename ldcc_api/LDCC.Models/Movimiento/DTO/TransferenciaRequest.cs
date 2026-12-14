namespace LDCC.Models.Movimiento.DTO;

public class TransferenciaRequest
{
    public int IdCuentaOrigen { get; set; }
    public int IdCuentaDestino { get; set; }
    public decimal Importe { get; set; }
}