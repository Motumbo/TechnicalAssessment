namespace Carglass.TechnicalAssessment.Backend.BL._Base.Exceptions;

/// <summary>
/// Error de negocio esperado. La capa de presentación lo traduce a un código HTTP 4xx.
/// </summary>
public abstract class BusinessException : Exception
{
    protected BusinessException(string message) : base(message)
    { }
}

/// <summary>El recurso solicitado no existe (HTTP 404).</summary>
public class EntityNotFoundException : BusinessException
{
    public EntityNotFoundException(string message) : base(message)
    { }
}

/// <summary>La operación entra en conflicto con el estado actual, p. ej. un duplicado (HTTP 409).</summary>
public class EntityConflictException : BusinessException
{
    public EntityConflictException(string message) : base(message)
    { }
}
