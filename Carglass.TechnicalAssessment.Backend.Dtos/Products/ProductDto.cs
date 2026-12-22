using Carglass.TechnicalAssessment.Backend.Dtos._Base;
using System.Text.Json.Serialization;

namespace Carglass.TechnicalAssessment.Backend.Dtos.Products;

/// <summary>
/// Represents product and sales information.
/// </summary>
public class ProductDto
{
    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the product.
    /// </summary>
    /// <example>Windshield Replacement</example>
    public string ProductName { get; set; }

    /// <summary>
    /// Gets or sets the product type.
    /// </summary>
    /// <example>10</example>
    public int ProductType { get; set; }

    /// <summary>
    /// Gets or sets the number of the terminal.
    /// </summary>
    /// <example>5</example>
    public int NumTerminal { get; set; }

    /// <summary>Fecha de venta, serializada como "yyyy-MM-dd HH:mm:ss".</summary>
    [JsonConverter(typeof(DateTimeJsonConverter))]
    public DateTime SoldAt { get; set; }
}
