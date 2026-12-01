using LDCC.Models.Cuenta.DTO;
using LDCC.Models.Movimiento.DTO;
using LDCC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LDCC.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CuentasController : ControllerBase
{
    private readonly ICuentaService _cuentaService;

    public CuentasController(ICuentaService cuentaService)
    {
        _cuentaService = cuentaService;
    }

    [HttpGet("saldos")]
    public async Task<ActionResult<List<CuentaDto>>>
        ObtenerCuentasConSaldosAsync()
    {
        var cuentas = await _cuentaService.ObtenerCuentasConSaldosAsync();
        return Ok(cuentas);
    }

    [HttpPost]
    public async Task<ActionResult<CuentaDto>> 
        CrearCuentaAsync([FromBody] CrearCuentaRequest request)
    {
        CuentaDto cuenta = await _cuentaService.CrearCuentaAsync(request);
        return StatusCode(StatusCodes.Status201Created, cuenta);
    }

    [HttpPost("depositar")]
    public async Task<ActionResult<MovimientoDto>> 
        InsertarDepositoAsync([FromBody] DepositoRequest request)
    {
        MovimientoDto DepositoMovimiento = await _cuentaService.InsertarDepositoAsync(request);
        return StatusCode(StatusCodes.Status201Created, DepositoMovimiento);
    }

    [HttpPost("retirar")]
    public async Task<ActionResult<MovimientoDto>>
        InsertarRetiroAsync([FromBody] RetiroRequest request)
    {
        MovimientoDto RetiroMovimiento = await _cuentaService.InsertarRetiroAsync(request);
        return StatusCode(StatusCodes.Status201Created, RetiroMovimiento);
    }

}