using AutoMapper;
using Carglass.TechnicalAssessment.Backend.BL._Base.Exceptions;
using Carglass.TechnicalAssessment.Backend.BL._Base.Interfaces;
using Carglass.TechnicalAssessment.Backend.Dtos.Products;
using Carglass.TechnicalAssessment.Backend.Entities.Products;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Carglass.TechnicalAssessment.Backend.BL.Products;

internal class ProductAppService : IProductAppService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<ProductDto> _productValidator;
    private readonly ILogger<ProductAppService> _logger;

    public ProductAppService(
        IProductRepository productRepository,
        IMapper mapper,
        IValidator<ProductDto> productValidator,
        ILogger<ProductAppService> logger)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _productValidator = productValidator;
        _logger = logger;
    }

    public void Create(ProductDto productDto)
    {
        ValidateDto(productDto);

        if (null != _productRepository.GetById(productDto.Id))
        {
            throw new EntityConflictException("Ya existe un producto con este Id");
        }

        var product = _mapper.Map<Product>(productDto);
        _productRepository.Create(product);
        _logger.LogInformation("Producto {ProductId} creado", product.Id);
    }

    public void Delete(ProductDto productDto)
    {
        var product = _productRepository.GetById(productDto.Id)
            ?? throw new EntityNotFoundException("No existe ningún producto con este Id");

        _productRepository.Delete(product);
        _logger.LogInformation("Producto {ProductId} eliminado", product.Id);
    }

    public IEnumerable<ProductDto> GetAll()
    {
        var products = _productRepository.GetAll();
        return _mapper.Map<IEnumerable<ProductDto>>(products);
    }

    public ProductDto GetById(params object[] keyValues)
    {
        var product = _productRepository.GetById(keyValues);
        return _mapper.Map<ProductDto>(product);
    }

    public void Update(ProductDto productDto)
    {
        ValidateDto(productDto);

        if (null == _productRepository.GetById(productDto.Id))
        {
            throw new EntityNotFoundException("No existe ningún producto con este Id");
        }

        var product = _mapper.Map<Product>(productDto);
        _productRepository.Update(product);
        _logger.LogInformation("Producto {ProductId} actualizado", product.Id);
    }

    private void ValidateDto(ProductDto productDto)
    {
        var validationResult = _productValidator.Validate(productDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException("El producto especificado no cumple los requisitos de validación.", validationResult.Errors);
        }
    }
}
