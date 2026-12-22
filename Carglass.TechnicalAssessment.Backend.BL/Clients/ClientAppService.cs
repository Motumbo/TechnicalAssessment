using AutoMapper;
using Carglass.TechnicalAssessment.Backend.BL._Base.Exceptions;
using Carglass.TechnicalAssessment.Backend.BL._Base.Interfaces;
using Carglass.TechnicalAssessment.Backend.Dtos.Clients;
using Carglass.TechnicalAssessment.Backend.Entities.Clients;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Carglass.TechnicalAssessment.Backend.BL.Clients;

internal class ClientAppService : IClientAppService
{
    private readonly IClientRepository _clientRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<ClientDto> _clientValidator;
    private readonly ILogger<ClientAppService> _logger;

    public ClientAppService(
        IClientRepository clientRepository,
        IMapper mapper,
        IValidator<ClientDto> validator,
        ILogger<ClientAppService> logger
    )
    {
        _clientRepository = clientRepository;
        _mapper = mapper;
        _clientValidator = validator;
        _logger = logger;
    }

    public IEnumerable<ClientDto> GetAll()
    {
        var clients = _clientRepository.GetAll();
        return _mapper.Map<IEnumerable<ClientDto>>(clients);
    }

    public ClientDto GetById(params object[] keyValues)
    {
        var client = _clientRepository.GetById(keyValues);
        return _mapper.Map<ClientDto>(client);
    }

    public void Create(ClientDto clientDto)
    {
        if (null != _clientRepository.GetById(clientDto.Id))
        {
            throw new EntityConflictException("Ya existe un cliente con este Id");
        }

        ValidateDto(clientDto);
        EnsureDocNumIsUnique(clientDto);

        var entity = _mapper.Map<Client>(clientDto);
        _clientRepository.Create(entity);
        _logger.LogInformation("Cliente {ClientId} creado", entity.Id);
    }

    public void Update(ClientDto clientDto)
    {
        if (null == _clientRepository.GetById(clientDto.Id))
        {
            throw new EntityNotFoundException("No existe ningún cliente con este Id");
        }

        ValidateDto(clientDto);
        EnsureDocNumIsUnique(clientDto);

        var entity = _mapper.Map<Client>(clientDto);
        _clientRepository.Update(entity);
        _logger.LogInformation("Cliente {ClientId} actualizado", entity.Id);
    }

    public void Delete(ClientDto clientDto)
    {
        if (null == _clientRepository.GetById(clientDto.Id))
        {
            throw new EntityNotFoundException("No existe ningún cliente con este Id");
        }

        var entity = _mapper.Map<Client>(clientDto);
        _clientRepository.Delete(entity);
        _logger.LogInformation("Cliente {ClientId} eliminado", entity.Id);
    }

    private void ValidateDto(ClientDto item)
    {
        var validationResult = _clientValidator.Validate(item);
        if (validationResult.Errors.Any())
        {
            string toShowErrors = string.Join("; ", validationResult.Errors.Select(s => s.ErrorMessage));
            throw new ValidationException("El cliente especificado no cumple los requisitos de validación.", validationResult.Errors);
        }
    }

    /// <summary>
    /// El DocNum no puede repetirse en ningún otro cliente (el propio cliente se excluye al actualizar).
    /// </summary>
    private void EnsureDocNumIsUnique(ClientDto clientDto)
    {
        var clientWithSameDocNum = _clientRepository.GetByDocNum(clientDto.DocNum);
        if (clientWithSameDocNum is not null && clientWithSameDocNum.Id != clientDto.Id)
        {
            throw new EntityConflictException("Ya existe otro cliente con este número de documento");
        }
    }
}