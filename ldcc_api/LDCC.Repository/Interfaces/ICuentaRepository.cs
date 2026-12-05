using LDCC.Models.Cuenta.Entity;
using LDCC.Models.Cuenta.DTO;

namespace LDCC.Repository.Interfaces;

public interface ICuentaRepository
{
    Task<List<Cuenta>> ObtenerCuentasConSaldosAsync();
    Task<Cuenta> CrearCuentaAsync(CrearCuentaRequest request);
}