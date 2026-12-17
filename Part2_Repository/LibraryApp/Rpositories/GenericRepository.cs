using LibraryApp.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Repositories;

public class GenericRepository<T> : IRepository<T> where T : class
{
    private readonly LibraryContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(LibraryContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public T? GetById(int id) => _dbSet.Find(id);
    public IEnumerable<T> GetAll() => _dbSet.ToList();
    public void Add(T entity) { _dbSet.Add(entity); _context.SaveChanges(); }
    public void Update(T entity) { _dbSet.Update(entity); _context.SaveChanges(); }
    public void Delete(int id)
    {
        var e = _dbSet.Find(id);
        if (e != null) { _dbSet.Remove(e); _context.SaveChanges(); }
    }

    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
    public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }
}
