using LDCC.Models.Movimiento.DTO;
using LDCC.Models.Movimiento.Entity;

namespace LDCC.Repository.Interfaces;

public interface IMovimientoRepository
{
    Task<Movimiento> InsertarDepositoAsync(DepositoRequest request);
    Task<Movimiento> InsertarRetiroAsync(RetiroRequest request);
    Task<List<Movimiento>> InsertarTransferenciaAsync(TransferenciaRequest request);
    Task<List<Movimiento>> ConsultarMovimientosAsync(int IdCuenta);
}