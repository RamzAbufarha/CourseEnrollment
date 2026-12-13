using CourseEnrollment.Domain.Interfaces;

namespace CourseEnrollment.Application.Repositories;

public class InMemoryRepository<T> : IRepository<T>
    where T : IEntity
{

    private readonly Dictionary<Guid, T> _items = new();

    public void Add(T entity)
    {
        _items.Add(entity.Id, entity);
    }

    public T? GetById(Guid id)
    {
        _items.TryGetValue(id, out T? entity);
        return entity;
        
    }

    public IEnumerable<T> GetAll()
    {
        return _items.Values;
    }

    public bool Remove(T entity)
    {
        return _items.Remove(entity.Id);
    }

    public IEnumerable<T> Find(Func<T, bool> predicate)
    {
        return _items.Values.Where(predicate);
    }
}