namespace PublishingHouse.Services.Interfaces.Repositories;

public interface IBaseRepository<T>
{
    public T GetById(object id);
    public IEnumerable<T> GetAll();
    public int Insert(T entity);
    public void Update(T entity);
    public void Delete(object Id);
}
