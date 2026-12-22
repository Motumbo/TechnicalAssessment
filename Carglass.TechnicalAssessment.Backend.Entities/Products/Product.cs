using Carglass.TechnicalAssessment.Backend.Entities._Base;

namespace Carglass.TechnicalAssessment.Backend.Entities.Products;


public class Product : IEntity
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public int ProductType { get; set; }
    public int NumTerminal { get; set; }
    public DateTime SoldAt { get; set; }
}

