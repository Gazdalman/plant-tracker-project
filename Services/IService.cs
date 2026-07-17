namespace PlantTracker.Services;

public interface IService<T>
    where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T existingEntity, object newEntityValues);
    void Delete(T entity);
    Task<bool> SaveChangesAsync();
}
