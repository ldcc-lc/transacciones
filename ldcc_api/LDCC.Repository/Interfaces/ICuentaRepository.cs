using LDCC.Models.Cuenta.DTO;
using LDCC.Models.Cuenta.Entity;

namespace LDCC.Repository.Interfaces;

public interface ICuentaRepository
{
    Task<List<SaldoCuentaDto>> ObtenerCuentasConSaldosAsync();
    Task<Cuenta> CrearCuentaAsync(CrearCuentaRequest request);
}