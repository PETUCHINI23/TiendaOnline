using Microsoft.EntityFrameworkCore;
using TiendaOnlineAPI.Data;
using TiendaOnlineAPI.Entities;
namespace TiendaOnlineAPI.Repositories;
public class Repository<T>(TiendaDbContext db) : IRepository<T> where T:class,IEntity {
 public Task<List<T>> GetAllAsync()=>db.Set<T>().AsNoTracking().ToListAsync();
 public Task<T?> GetByIdAsync(int id)=>db.Set<T>().FirstOrDefaultAsync(x=>x.Id==id);
 public async Task AddAsync(T entity)=>await db.Set<T>().AddAsync(entity);
 public void Update(T entity)=>db.Set<T>().Update(entity);
 public void Delete(T entity)=>db.Set<T>().Remove(entity);
 public Task SaveAsync()=>db.SaveChangesAsync();
}
