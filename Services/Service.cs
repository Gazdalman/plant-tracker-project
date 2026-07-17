using Microsoft.EntityFrameworkCore;

namespace PlantTracker.Services;

public class Service<T> : IService<T>
    where T : class
{
    private readonly ProjectContext _context;
    private readonly DbSet<T> _dbSet;

    public Service(ProjectContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

    public void Update(T existingEntity, object newEntityValues) =>
        _context.Entry(existingEntity).CurrentValues.SetValues(newEntityValues);

    public void Delete(T entity) => _dbSet.Remove(entity);

    public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;
}
