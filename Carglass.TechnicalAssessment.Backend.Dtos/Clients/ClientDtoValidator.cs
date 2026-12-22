using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.Dtos.Clients;

/// <summary>
/// Validates the required fields and document rules for a client DTO.
/// </summary>
public class ClientDtoValidator : AbstractValidator<ClientDto>
{
    /// <summary>
    /// Identifies the NIF document type.
    /// </summary>
    public const string NifDocType = "nif";

    /// <summary>8 dígitos seguidos de 1 letra.</summary>
    public const string NifPattern = @"^[0-9]{8}[A-Za-z]\z";

    /// <summary>
    /// Valida las propiedades de un objeto <see cref="ClientDto" />.
    /// </summary>
    public ClientDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEqual(default(int))
            .WithMessage("El Id del cliente es necesario.");

        RuleFor(x => x.DocType)
            .NotEmpty()
            .WithMessage("El tipo de documento es necesario.")
            .MaximumLength(25)
            .WithMessage("El tipo de documento tiene una longitud máxima de 25 caracteres.");

        RuleFor(x => x.DocNum)
            .NotEmpty()
            .WithMessage("El número de documento es necesario.")
            .MaximumLength(12)
            .WithMessage("El número de documento tiene una longitud máxima de 12 caracteres.");

        RuleFor(x => x.DocNum)
            .Matches(NifPattern)
            .WithMessage("El número de documento no cumple el formato de NIF (8 dígitos y 1 letra).")
            .When(x => IsNif(x.DocType) && !string.IsNullOrEmpty(x.DocNum));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("El email es necesario.")
            .EmailAddress()
            .WithMessage("El email no cumple el formato adecuado.");

        // ... More validations (It is not necessary to create them)
    }

    private static bool IsNif(string docType)
    => string.Equals(docType?.Trim(), NifDocType, StringComparison.OrdinalIgnoreCase);
}
