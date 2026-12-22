using Carglass.TechnicalAssessment.Backend.DL.Repositories._Base.Interfaces;
using Carglass.TechnicalAssessment.Backend.DL.Repositories.InMemory._Base;
using Carglass.TechnicalAssessment.Backend.Entities.Products;

namespace Carglass.TechnicalAssessment.Backend.DL.Repositories.InMemory.Products;

public class ProductIMRepository : InMemoryCrudRepository<Product>, IProductRepository
{
    public ProductIMRepository()
        : base(new[]
        {
            new Product()
            {
                Id = 1111111,
                ProductName = "Cristal ventanilla delantera",
                ProductType = 25,
                NumTerminal = 933933933,
                SoldAt = new DateTime(2019, 1, 9, 14, 26, 17)
            },
            new Product()
            {
                Id = 2,
                ProductName = "Cristal luneta trasera",
                ProductType = 2,
                NumTerminal = 933933966,
                SoldAt = new DateTime(2026, 12, 22, 14, 26, 17)
            }
        })
    { }
}
