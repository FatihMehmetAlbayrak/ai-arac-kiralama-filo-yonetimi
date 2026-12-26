using System.Linq.Expressions;
using AracKiralama.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.DataAccess.Repositories;

public class EfRepository<T> : IRepository<T> where T : class
{
    protected readonly AracKiralamaDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public EfRepository(AracKiralamaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual List<T> GetAll() => _dbSet.AsNoTracking().ToList();

    public virtual List<T> Find(Expression<Func<T, bool>> predicate) =>
        _dbSet.AsNoTracking().Where(predicate).ToList();

    public virtual T? GetById(int id) => _dbSet.Find(id);

    public virtual void Add(T entity)
    {
        _dbSet.Add(entity);
        _context.SaveChanges();
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
        _context.SaveChanges();
    }

    public virtual void Delete(int id)
    {
        var entity = _dbSet.Find(id);
        if (entity is null) return;
        _dbSet.Remove(entity);
        _context.SaveChanges();
    }

    public void SaveChanges() => _context.SaveChanges();
}
