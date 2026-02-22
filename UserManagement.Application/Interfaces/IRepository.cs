using Domain.Entities;

namespace Application.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T> CreateAsync(T entity);
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> SearchAsync(string keyword);
    Task<T?> UpdateAsync(T entity);
    Task<bool> DeleteAsync(Guid id); 
}
