using LDCC.Repository.Interfaces;
using LDCC.Services.Interfaces;
using LDCC.Models.Movimiento.DTO;
using LDCC.Models.Cuenta.DTO;
using LDCC.Models.Cuenta.Entity;
using LDCC.Models.Movimiento.Entity;



namespace LDCC.Services.Services;

public class CuentaService : ICuentaService
{
    private readonly ICuentaRepository _cuentaRepository;

    public CuentaService(ICuentaRepository cuentaRepository)
    {
        _cuentaRepository = cuentaRepository;
    }

    // Cuentas con saldos
    public async Task<List<CuentaDto>> ObtenerCuentasConSaldosAsync()
    {
        List<Cuenta> cuentas = await _cuentaRepository.ObtenerCuentasConSaldosAsync();

        var cuentasDto = new List<CuentaDto>();

        foreach (Cuenta cuenta in cuentas)
        {
            cuentasDto.Add(new CuentaDto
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
            });
        }

        return cuentasDto;
    }

    // Crear Cuenta

    public async Task<CuentaDto> CrearCuentaAsync(CrearCuentaRequest request)
    {
        Cuenta cuenta = await _cuentaRepository.CrearCuentaAsync(request);

        return new CuentaDto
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

    //Insertar Deposito
    public async Task<MovimientoDto> InsertarDepositoAsync(DepositoRequest request)
    {
        Movimiento DepositoMovimiento = await _cuentaRepository.InsertarDepositoAsync(request);

        return new MovimientoDto
        {
            Id = DepositoMovimiento.Id,
            IdCuenta = DepositoMovimiento.IdCuenta,
            FechaMovimiento = DepositoMovimiento.FechaMovimiento,
            TipoMovimiento = DepositoMovimiento.TipoMovimiento.ToString(),
            Importe = DepositoMovimiento.Importe,
            FechaModificacion = DepositoMovimiento.FechaModificacion
        };
    }


    //Insertar Retiro
    public async Task<MovimientoDto> InsertarRetiroAsync(RetiroRequest request)
    {
        Movimiento RetiroMovimiento = await _cuentaRepository.InsertarRetiroAsync(request);

        return new MovimientoDto
        {
            Id = RetiroMovimiento.Id,
            IdCuenta = RetiroMovimiento.IdCuenta,
            FechaMovimiento = RetiroMovimiento.FechaMovimiento,
            TipoMovimiento = RetiroMovimiento.TipoMovimiento.ToString(),
            Importe = RetiroMovimiento.Importe,
            FechaModificacion = RetiroMovimiento.FechaModificacion
        };
    }
}