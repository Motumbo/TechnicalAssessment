using Carglass.TechnicalAssessment.Backend.Entities.Clients;

namespace Carglass.TechnicalAssessment.Backend.DL.Repositories._Base.Interfaces;

public interface IClientRepository : ICrudRepository<Client>
{
    Client? GetByDocNum(string docNum);
}
