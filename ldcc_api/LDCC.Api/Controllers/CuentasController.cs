using LDCC.Models.Cuenta.DTO;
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

    [HttpGet("cuentas")]
    public async Task<ActionResult<List<CuentaDto>>>
        ObtenerCuentasConSaldosAsync()
    {
        var cuentas = await _cuentaService.ObtenerCuentasConSaldosAsync();
        return Ok(cuentas);
    }

    [HttpPost("crear_cuenta")]
    public async Task<ActionResult<CuentaDto>> 
        CrearCuentaAsync([FromBody] CrearCuentaRequest request)
    {
        CuentaDto cuenta = await _cuentaService.CrearCuentaAsync(request);
        return StatusCode(StatusCodes.Status201Created, cuenta);
    }
}