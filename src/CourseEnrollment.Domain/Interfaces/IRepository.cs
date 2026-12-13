namespace CourseEnrollment.Domain.Interfaces;

public interface IRepository<T> where T : IEntity
{
    void Add(T entity);
    T? GetById(Guid id);

    IEnumerable<T> GetAll();
    bool Remove(T entity);
    IEnumerable<T> Find(Func<T, bool> predicate);
    
}