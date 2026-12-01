using LDCC.Models.Cuenta.DTO;
using LDCC.Models.Movimiento.DTO;


namespace LDCC.Services.Interfaces;

public interface ICuentaService
{
    Task<List<CuentaDto>> ObtenerCuentasConSaldosAsync();

    Task<CuentaDto> CrearCuentaAsync(CrearCuentaRequest request);

    Task<MovimientoDto> InsertarDepositoAsync(DepositoRequest request);

    Task<MovimientoDto> InsertarRetiroAsync(RetiroRequest request);
}