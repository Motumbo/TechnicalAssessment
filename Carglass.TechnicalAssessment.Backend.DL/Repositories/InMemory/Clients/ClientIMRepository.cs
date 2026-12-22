using Carglass.TechnicalAssessment.Backend.DL.Repositories._Base.Interfaces;
using Carglass.TechnicalAssessment.Backend.DL.Repositories.InMemory._Base;
using Carglass.TechnicalAssessment.Backend.Entities.Clients;

namespace Carglass.TechnicalAssessment.Backend.DL.Repositories.InMemory.Clients;

public class ClientIMRepository : InMemoryCrudRepository<Client>, IClientRepository
{
    public ClientIMRepository() : base(new[]
        {
            new Client()
            {
                Id = 1,
                DocType = "nif",
                DocNum = "11223344E",
                Email = "eromani@sample.com",
                GivenName = "Enriqueta",
                FamilyName1 = "Romani",
                Phone = "668668668"
            },
            new Client()
            {
                Id = 2,
                DocType = "nif",
                DocNum = "22223344E",
                Email = "mail@mail.com",
                GivenName = "Guido",
                FamilyName1 = "Tomas",
                Phone = "111111111"
            }
        })
    { }

    public Client? GetByDocNum(string docNum)
    {
        return FindFirst(x => string.Equals(x.DocNum, docNum, StringComparison.OrdinalIgnoreCase));
    }
}
