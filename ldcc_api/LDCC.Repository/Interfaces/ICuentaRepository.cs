using LDCC.Models.Cuenta.Entity;
using LDCC.Models.Movimiento.Entity;
using LDCC.Models.Cuenta.DTO;

namespace LDCC.Repository.Interfaces;

public interface ICuentaRepository
{
    Task<List<Cuenta>> ObtenerCuentasConSaldosAsync();
    Task<Cuenta> CrearCuentaAsync(CrearCuentaRequest request);
    Task<Movimiento> InsertarDepositoAsync(DepositoRequest request);
    Task<Movimiento> InsertarRetiroAsync(RetiroRequest request);
}