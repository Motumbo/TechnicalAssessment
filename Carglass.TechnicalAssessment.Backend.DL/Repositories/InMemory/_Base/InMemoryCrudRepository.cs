using Carglass.TechnicalAssessment.Backend.BL._Base.Exceptions;
using Carglass.TechnicalAssessment.Backend.BL._Base.Interfaces;
using Carglass.TechnicalAssessment.Backend.Entities._Base;

namespace Carglass.TechnicalAssessment.Backend.DL.Repositories.InMemory._Base;

/// <summary>
/// Implementación generica base de un repositorio CRUD en memoria.
/// Se registra como singleton, por lo que el acceso a la colección se sincroniza con un lock para evitar condiciones de carrera.
/// </summary>
public abstract class InMemoryCrudRepository<TEntity> : ICrudRepository<TEntity>
    where TEntity : class, IEntity
{
    private readonly ICollection<TEntity> _items;
    private readonly object _sync = new();

    protected InMemoryCrudRepository(IEnumerable<TEntity> seed)
    {
        _items = seed.ToList();
    }

    /// <summary>
    /// Retrieves all entities.
    /// </summary>
    /// <remarks>The returned collection is independent of the repository's internal collection.</remarks>
    /// <returns>A snapshot of all entities in the repository.</returns>
    public IEnumerable<TEntity> GetAll()
    {
        lock (_sync)
        {
            return _items.ToList();
        }
    }

    /// <summary>
    /// Retrieves an entity by its integer identifier.  
    /// </summary>
    /// <param name="keyValues">The identifier key; exactly one integer value is required.</param>
    /// <returns>The matching entity, or <c>null</c> if no entity has the specified identifier.</returns>
    /// <exception cref="ArgumentException">No key values are supplied, multiple key values are supplied, or the supplied key is not an integer.</exception>
    public TEntity? GetById(params object[] keyValues)
    {
        if (keyValues is null || keyValues.Length != 1 || keyValues[0] is not int id)
        {
            throw new ArgumentException("Se esperaba una única clave de tipo int.", nameof(keyValues));
        }

        lock (_sync)
        {
            return _items.SingleOrDefault(x => x.Id == id);
        }
    }

    /// <summary>
    /// Adds a new entity to the repository.
    /// </summary>
    /// <param name="item">The entity to add.</param>
    /// <exception cref="EntityConflictException">An entity with the specified ID already exists.</exception>
    public void Create(TEntity item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_sync)
        {
            var toCreateItem = _items.FirstOrDefault(x => x.Id == item.Id);
            if (toCreateItem is not null)
            {
                throw new EntityConflictException($"Ya existe un elemento con Id {item.Id}.");
            }

            EnsureCanSave(item);
            _items.Add(item);
        }
    }

    /// <summary>
    /// Updates an existing item in the repository.     
    /// </summary>
    /// <param name="item">The item to update.</param>
    /// <exception cref="EntityNotFoundException">No item exists with the specified identifier.</exception>
    public void Update(TEntity item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_sync)
        {
            var toUpdateItem = _items.FirstOrDefault(x => x.Id == item.Id)
                ?? throw new EntityNotFoundException($"No existe ningún elemento con Id {item.Id}.");

            EnsureCanSave(item);
            _items.Remove(toUpdateItem);
            _items.Add(item);
        }
    }

    /// <summary>
    /// Elimina un elemento del repositorio.
    /// </summary>
    /// <param name="item">El elemento a eliminar.</param>
    /// <exception cref="EntityNotFoundException">No item exists with the specified identifier.</exception>
    public void Delete(TEntity item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_sync)
        {
            var toDeleteItem = _items.SingleOrDefault(x => x.Id.Equals(item.Id))
                ?? throw new EntityNotFoundException($"No existe ningún elemento con Id {item.Id}.");

            _items.Remove(toDeleteItem);
        }
    }

    /// <summary>
    /// Busca el primer elemento que cumple el predicado, dentro del lock.
    /// </summary>
    /// <param name="predicate">El predicado a evaluar.</param>
    protected TEntity? FindFirst(Func<TEntity, bool> predicate)
    {
        lock (_sync)
        {
            return _items.FirstOrDefault(predicate);
        }
    }

    /// <summary>
    /// Comprueba las restricciones propias de la entidad antes de guardarla.
    /// Se ejecuta dentro del lock, para que comprobar y guardar sea una sola operación.
    /// </summary>
    /// <param name="item">El elemento que se va a guardar.</param>
    protected virtual void EnsureCanSave(TEntity item)
    { }
}