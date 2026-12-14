using LDCC.Models.Movimiento.DTO;

namespace LDCC.Services.Interfaces;

public interface IMovimientoService
{
    Task<MovimientoDto> InsertarDepositoAsync(DepositoRequest request);
    Task<MovimientoDto> InsertarRetiroAsync(RetiroRequest request);
    Task<TransferenciaResponse> InsertarTransferenciaAsync(TransferenciaRequest request);
    Task<List<MovimientoDto>> ConsultarMovimientosAsync(int IdCuenta);

}