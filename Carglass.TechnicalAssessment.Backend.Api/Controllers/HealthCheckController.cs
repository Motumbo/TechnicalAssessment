using Microsoft.AspNetCore.Mvc;

namespace Carglass.TechnicalAssessment.Backend.Api.Controllers;

/// <summary>
/// Comprobación de disponibilidad de la API para el servicio de monitorización.
/// </summary>
[ApiController]
[Route("[controller]")]
public class HealthCheckController : ControllerBase
{
    /// <summary>Devuelve 200 OK si la API está levantada.</summary>
    [HttpGet("[action]")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult KeepAlive()
    {
        return Ok();
    }
}
