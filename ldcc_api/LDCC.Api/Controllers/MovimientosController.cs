using LDCC.Models.Movimiento.DTO;
using LDCC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LDCC.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovimientosController : ControllerBase
{
	private readonly IMovimientoService _movimientoService;

	public MovimientosController(IMovimientoService movimientoService)
	{
		_movimientoService = movimientoService;
	}

	[HttpPost("depositar")]
	public async Task<ActionResult<MovimientoDto>>
		InsertarDepositoAsync([FromBody] DepositoRequest request)
	{
		MovimientoDto DepositoMovimiento = await _movimientoService.InsertarDepositoAsync(request);
		return StatusCode(StatusCodes.Status201Created, DepositoMovimiento);
	}

	[HttpPost("retirar")]
	public async Task<ActionResult<MovimientoDto>>
		InsertarRetiroAsync([FromBody] RetiroRequest request)
	{
		MovimientoDto RetiroMovimiento = await _movimientoService.InsertarRetiroAsync(request);
		return StatusCode(StatusCodes.Status201Created, RetiroMovimiento);
	}

    [HttpPost("transferir")]
    public async Task<ActionResult<TransferenciaResponse>>
    InsertarTransferenciaAsync([FromBody] TransferenciaRequest request)
    {
        TransferenciaResponse TransferenciaMovimiento = await _movimientoService.InsertarTransferenciaAsync(request);
        return StatusCode(StatusCodes.Status201Created, TransferenciaMovimiento);
    }

    [HttpGet("cuenta/{idCuenta:int}")]
    public async Task<ActionResult<List<MovimientoDto>>>
    ConsultarMovimientosAsync([FromRoute] int idCuenta)
    {
        List<MovimientoDto> movimientos = await _movimientoService.ConsultarMovimientosAsync(idCuenta);
        return Ok(movimientos);
    }


}