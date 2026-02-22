using Application.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace UserManagement.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T> CreateAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public async Task<IEnumerable<T>> SearchAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return await _dbSet.ToListAsync();

        // پیدا کردن تمام پراپرتی‌های رشته‌ای
        var stringProps = typeof(T).GetProperties()
            .Where(p => p.PropertyType == typeof(string))
            .ToList();

        if (!stringProps.Any())
            return await _dbSet.ToListAsync();

        // ساختن شرط OR برای تمام پراپرتی‌ها
        var parameter = Expression.Parameter(typeof(T), "e");
        var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
        var constant = Expression.Constant(keyword, typeof(string));

        Expression? orCondition = null;

        foreach (var prop in stringProps)
        {
            var property = Expression.Property(parameter, prop);
            // چک کردن null نبودن پراپرتی قبل از جستجو
            var notNull = Expression.NotEqual(property, Expression.Constant(null, typeof(string)));
            var call = Expression.Call(property, containsMethod!, constant);
            var condition = Expression.AndAlso(notNull, call);

            orCondition = orCondition == null ? condition : Expression.OrElse(orCondition, condition);
        }

        var lambda = Expression.Lambda<Func<T, bool>>(orCondition!, parameter);

        return await _dbSet.Where(lambda).AsNoTracking().ToListAsync();
    }

    public async Task<T?> UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await _context.Users
        .IgnoreQueryFilters()
        .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null || user.IsDeleted)
            return false;

        user.IsDeleted = true;

        await _context.SaveChangesAsync();
        return true;
    }
}
