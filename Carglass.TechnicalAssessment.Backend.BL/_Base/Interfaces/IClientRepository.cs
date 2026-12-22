using Carglass.TechnicalAssessment.Backend.Entities.Clients;

namespace Carglass.TechnicalAssessment.Backend.BL._Base.Interfaces;

public interface IClientRepository : ICrudRepository<Client>
{
    Client? GetByDocNum(string docNum);
}
