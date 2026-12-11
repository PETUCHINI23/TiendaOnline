using TiendaOnlineAPI.Entities;
using TiendaOnlineAPI.Repositories;
namespace TiendaOnlineAPI.Services;
public record ServiceResult<T>(T? Data,string? Error=null,bool NotFound=false);
public interface ICrudService<TRead,TCreate,TUpdate> where TRead:class {
 Task<List<TRead>> GetAllAsync(); Task<ServiceResult<TRead>> GetByIdAsync(int id);
 Task<ServiceResult<TRead>> CreateAsync(TCreate dto); Task<ServiceResult<TRead>> UpdateAsync(int id,TUpdate dto); Task<bool> DeleteAsync(int id);
}
public class CrudService<TEntity,TRead,TCreate,TUpdate> : ICrudService<TRead,TCreate,TUpdate>
 where TEntity:class,IEntity where TRead:class where TCreate:class where TUpdate:class
{
 private readonly IRepository<TEntity> repo; private readonly Func<TEntity,TRead> toRead;
 private readonly Func<TCreate,TEntity> fromCreate; private readonly Action<TEntity,TUpdate> applyUpdate;
 private readonly Func<TCreate,Task<string?>>? validateCreate; private readonly Func<TUpdate,Task<string?>>? validateUpdate;
 public CrudService(IRepository<TEntity> repo,Func<TEntity,TRead> toRead,Func<TCreate,TEntity> fromCreate,Action<TEntity,TUpdate> applyUpdate,Func<TCreate,Task<string?>>? validateCreate=null,Func<TUpdate,Task<string?>>? validateUpdate=null){this.repo=repo;this.toRead=toRead;this.fromCreate=fromCreate;this.applyUpdate=applyUpdate;this.validateCreate=validateCreate;this.validateUpdate=validateUpdate;}
 public async Task<List<TRead>> GetAllAsync()=>(await repo.GetAllAsync()).Select(toRead).ToList();
 public async Task<ServiceResult<TRead>> GetByIdAsync(int id){var e=await repo.GetByIdAsync(id);return e is null?new(null,"No encontrado",true):new(toRead(e));}
 public async Task<ServiceResult<TRead>> CreateAsync(TCreate dto){var error=validateCreate is null?null:await validateCreate(dto);if(error!=null)return new(null,error);var e=fromCreate(dto);await repo.AddAsync(e);await repo.SaveAsync();return new(toRead(e));}
 public async Task<ServiceResult<TRead>> UpdateAsync(int id,TUpdate dto){var e=await repo.GetByIdAsync(id);if(e is null)return new(null,"No encontrado",true);var error=validateUpdate is null?null:await validateUpdate(dto);if(error!=null)return new(null,error);applyUpdate(e,dto);await repo.SaveAsync();return new(toRead(e));}
 public async Task<bool> DeleteAsync(int id){var e=await repo.GetByIdAsync(id);if(e is null)return false;repo.Delete(e);await repo.SaveAsync();return true;}
}
