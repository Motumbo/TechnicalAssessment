using AutoMapper;
using Carglass.TechnicalAssessment.Backend.BL.Exceptions;
using Carglass.TechnicalAssessment.Backend.DL.Repositories._Base.Interfaces;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal class ClientAppService : IClientAppService
{
    private readonly IClientRepository _clientRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<ClientDto> _clientValidator;
    private readonly ILogger<ClientAppService> _logger;

    public ClientAppService(
        IClientRepository clientRepository,
        IMapper mapper,
        IValidator<ClientDto> validator
    )
    {
        _clientRepository = clientRepository;
        _mapper = mapper;
        _clientValidator = validator;
    }

    public IEnumerable<ClientDto> GetAll()
    {
        var moneySpenders = _clientRepository.GetAll();
        return _mapper.Map<IEnumerable<ClientDto>>(moneySpenders);
    }

    public ClientDto GetById(params object[] keyValues)
    {
        var theOne = _clientRepository.GetById(keyValues);
        return _mapper.Map<ClientDto>(theOne);
    }

    public void Create(ClientDto clientDto)
    {
        if (null != _clientRepository.GetById(clientDto.Id))
        {
            throw new Exception("Ya existe un cliente con este Id");
        }

        ValidateDto(clientDto);
        EnsureDocNumIsUnique(clientDto);

        var entity = _mapper.Map<Client>(clientDto);
        _clientRepository.Create(entity);
    }

    public void Update(ClientDto clientDto)
    {
        if (null == _clientRepository.GetById(clientDto.Id))
        {
            throw new Exception("No existe ningún cliente con este Id");
        }

        ValidateDto(clientDto);
        EnsureDocNumIsUnique(clientDto);

        var entity = _mapper.Map<Client>(clientDto);
        _clientRepository.Update(entity);
    }

    public void Delete(ClientDto clientDto)
    {
        if (null == _clientRepository.GetById(clientDto.Id))
        {
            throw new Exception("No existe ningún cliente con este Id");
        }

        var entity = _mapper.Map<Client>(clientDto);
        _clientRepository.Delete(entity);
    }

    private void ValidateDto(ClientDto item)
    {
        var validationResult = _clientValidator.Validate(item);
        if (validationResult.Errors.Any())
        {
            string toShowErrors = string.Join("; ", validationResult.Errors.Select(s => s.ErrorMessage));
            throw new Exception($"El cliente especificado no cumple los requisitos de validación. Errores: '{toShowErrors}'");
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