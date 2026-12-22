namespace Carglass.TechnicalAssessment.Backend.Dtos.Clients;

/// <summary>
/// Represents a client and its identification and contact information.
/// </summary>
public class ClientDto
{
    /// <summary>
    /// Unique identifier of the client.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// Type of identity document. When it is "nif", the format of <see cref="DocNum"/> is validated.
    /// </summary>
    /// <example>nif</example>
    public string DocType { get; set; }

    /// <summary>
    /// Identity document number. It must be unique among all clients.
    /// For a NIF, it consists of 8 digits followed by a letter.
    /// </summary>
    /// <example>12345678Z</example>
    public string DocNum { get; set; }

    /// <summary>
    /// Contact email address.
    /// </summary>
    /// <example>jane.doe@example.com</example>
    public string Email { get; set; }

    /// <summary>
    /// First name of the client.
    /// </summary>
    /// <example>Jane</example>
    public string GivenName { get; set; }

    /// <summary>
    /// First surname of the client.
    /// </summary>
    /// <example>Doe</example>
    public string FamilyName1 { get; set; }

    /// <summary>
    /// Contact phone number.
    /// </summary>
    /// <example>600000000</example>
    public string Phone { get; set; }
}