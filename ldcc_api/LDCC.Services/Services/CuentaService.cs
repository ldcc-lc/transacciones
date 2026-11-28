using LDCC.Models.Cuenta.DTO;
using LDCC.Repository.Interfaces;
using LDCC.Services.Interfaces;
using LDCC.Models.Cuenta.Entity;

namespace LDCC.Services.Services;

public class CuentaService : ICuentaService
{
    private readonly ICuentaRepository _cuentaRepository;

    public CuentaService(ICuentaRepository cuentaRepository)
    {
        _cuentaRepository = cuentaRepository;
    }

    // Cuentas con saldos
    public Task<List<SaldoCuentaDto>> ObtenerCuentasConSaldosAsync()
    {
        return _cuentaRepository.ObtenerCuentasConSaldosAsync();
    }

    // Crear Cuenta

    public async Task<SaldoCuentaDto> CrearCuentaAsync(CrearCuentaRequest request)
    {
        Cuenta cuenta = await _cuentaRepository.CrearCuentaAsync(request);

        return new SaldoCuentaDto
        {
            Id = cuenta.Id,
            IdMoneda = cuenta.IdMoneda,
            NumeroCuenta = cuenta.NumeroCuenta,
            TipoCuenta = cuenta.TipoCuenta,
            Nombre = cuenta.Nombre,
            Saldo = cuenta.Saldo,
            CodigoMoneda = cuenta.CodigoMoneda,
            NombreMoneda = cuenta.NombreMoneda,
            FechaCreacion = cuenta.FechaCreacion,
            FechaModificacion = cuenta.FechaModificacion
        };
    }
}