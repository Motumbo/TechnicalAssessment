using Carglass.TechnicalAssessment.Backend.BL.Clients;
using Carglass.TechnicalAssessment.Backend.Dtos.Clients;
using Microsoft.AspNetCore.Mvc;

namespace Carglass.TechnicalAssessment.Backend.Api.Controllers;

/// <summary>
/// CRUD de clientes.
/// </summary>
[ApiController]
[Route("clients")]
[Produces("application/json")]
public class ClientsController : ControllerBase
{
    private readonly IClientAppService _clientAppService;

    /// <summary>
    /// Initializes a new instance of the ClientsController class.
    /// </summary>
    /// <param name="clientAppService">The client application service.</param>
    public ClientsController(IClientAppService clientAppService)
    {
        this._clientAppService = clientAppService;
    }

    /// <summary>Devuelve todos los clientes.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClientDto>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        return Ok(_clientAppService.GetAll());
    }

    /// <summary>Devuelve un cliente por su Id.</summary>
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var client = _clientAppService.GetById(id);
        return client is null ? NotFound() : Ok(client);
    }

    /// <summary>Crea un cliente. El Id y el DocNum no pueden repetirse.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] ClientDto dto)
    {
        _clientAppService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    /// <summary>Actualiza un cliente existente.</summary>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Update([FromBody] ClientDto dto)
    {
        _clientAppService.Update(dto);
        return Ok();
    }

    /// <summary>Elimina un cliente (se identifica por el Id del cuerpo).</summary>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult Delete([FromBody] ClientDto dto)
    {
        _clientAppService.Delete(dto);
        return Ok();
    }
}