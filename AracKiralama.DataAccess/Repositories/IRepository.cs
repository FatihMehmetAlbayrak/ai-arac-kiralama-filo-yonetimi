using System.Linq.Expressions;

namespace AracKiralama.DataAccess.Repositories;

/// <summary>
/// Tüm varlıklar için generic veri erişim sözleşmesi (Interface & Generic).
/// </summary>
public interface IRepository<T> where T : class
{
    List<T> GetAll();
    List<T> Find(Expression<Func<T, bool>> predicate);
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);
    void SaveChanges();
}
