namespace Carglass.TechnicalAssessment.Backend.DL.Repositories._Base.Interfaces;

public interface ICrudRepository<TEntity>
{
    IEnumerable<TEntity> GetAll();
    TEntity? GetById(params object[] keyValues);

    void Create(TEntity item);
    void Update(TEntity item);
    void Delete(TEntity item);
}
