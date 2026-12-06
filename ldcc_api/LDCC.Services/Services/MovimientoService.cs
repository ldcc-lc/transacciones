using LDCC.Repository.Interfaces;
using LDCC.Services.Interfaces;
using LDCC.Models.Movimiento.DTO;
using LDCC.Models.Movimiento.Entity;

namespace LDCC.Services.Services;

public class MovimientoService : IMovimientoService
{
    private readonly IMovimientoRepository _movimientoRepository;

    public MovimientoService(IMovimientoRepository movimientoRepository)
    {
        _movimientoRepository = movimientoRepository;
    }

    //Insertar Deposito
    public async Task<MovimientoDto> InsertarDepositoAsync(DepositoRequest request)
    {
        Movimiento DepositoMovimiento = await _movimientoRepository.InsertarDepositoAsync(request);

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
        Movimiento RetiroMovimiento = await _movimientoRepository.InsertarRetiroAsync(request);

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

    //Insertar Transferencia
    public async Task<TransferenciaResponse> InsertarTransferenciaAsync(TransferenciaRequest request)
    {
        List<Movimiento> movimientos = await _movimientoRepository.InsertarTransferenciaAsync(request);

        Movimiento? retiro = movimientos.SingleOrDefault(m =>
            m.IdCuenta == request.IdCuentaOrigen &&
            m.TipoMovimiento == 'D');

        Movimiento? deposito = movimientos.SingleOrDefault(m =>
            m.IdCuenta == request.IdCuentaDestino &&
            m.TipoMovimiento == 'A');

        if (retiro is null || deposito is null)
        {
            throw new InvalidOperationException(
                "La transferencia no devolvió los movimientos esperados.");
        }

        return new TransferenciaResponse
        {
            IdCuentaOrigen = request.IdCuentaOrigen,
            IdCuentaDestino = request.IdCuentaDestino,
            Importe = request.Importe,

            MovimientoRetiro = new MovimientoDto
            {
                Id = retiro.Id,
                IdCuenta = retiro.IdCuenta,
                FechaMovimiento = retiro.FechaMovimiento,
                TipoMovimiento = retiro.TipoMovimiento.ToString(),
                Importe = retiro.Importe,
                FechaModificacion = retiro.FechaModificacion
            },

            MovimientoDeposito = new MovimientoDto
            {
                Id = deposito.Id,
                IdCuenta = deposito.IdCuenta,
                FechaMovimiento = deposito.FechaMovimiento,
                TipoMovimiento = deposito.TipoMovimiento.ToString(),
                Importe = deposito.Importe,
                FechaModificacion = deposito.FechaModificacion
            }
        };
    }

    // Consultar los movimientos por cuenta
    public async Task<List<MovimientoDto>> ConsultarMovimientosAsync(int IdCuenta)
    {
        List<Movimiento> movimientos = await _movimientoRepository.ConsultarMovimientosAsync(IdCuenta);

        var movimientosDto = new List<MovimientoDto>();

        foreach (Movimiento movimiento in movimientos)
        {
            movimientosDto.Add(new MovimientoDto
            {
                Id = movimiento.Id,
                IdCuenta = movimiento.IdCuenta,
                FechaMovimiento = movimiento.FechaMovimiento,
                TipoMovimiento = movimiento.TipoMovimiento.ToString(),
                Importe = movimiento.Importe,
                FechaModificacion = movimiento.FechaModificacion

            });
        }

        return movimientosDto;
    }

}

