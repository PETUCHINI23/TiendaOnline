using TiendaOnlineAPI.Entities;
namespace TiendaOnlineAPI.Repositories;
public interface IRepository<T> where T:class,IEntity {
 Task<List<T>> GetAllAsync(); Task<T?> GetByIdAsync(int id); Task AddAsync(T entity);
 void Update(T entity); void Delete(T entity); Task SaveAsync();
}
