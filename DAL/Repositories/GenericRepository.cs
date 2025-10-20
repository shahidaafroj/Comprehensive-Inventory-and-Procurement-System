using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FinalProject_R62_GA.DAL.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public IQueryable<T> GetAll()
        {
            return _dbSet.AsQueryable();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }        

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

        public async Task<bool> IsDuplicateAsync(Expression<Func<T, bool>> predicate, int? id = null)
        {
            if (id == null)
            {
                return await _dbSet.AnyAsync(predicate);
            }

            // Create a parameter expression for the entity
            var parameter = Expression.Parameter(typeof(T), "e");

            // Get the Id property (works for both "Id" and "CategoryId" etc.)
            var idProperty = typeof(T).GetProperty("Id") ?? typeof(T).GetProperty($"{typeof(T).Name}Id");

            if (idProperty == null)
            {
                throw new InvalidOperationException($"Entity {typeof(T).Name} does not have an Id property");
            }

            // Create expression: e.Id != id
            var idExpression = Expression.Property(parameter, idProperty);
            var constantExpression = Expression.Constant(id, idProperty.PropertyType);
            var notEqualExpression = Expression.NotEqual(idExpression, constantExpression);

            // Combine with the original predicate: e.Id != id && predicate(e)
            var originalPredicate = predicate;
            var combinedExpression = Expression.AndAlso(notEqualExpression,
                Expression.Invoke(originalPredicate, parameter));

            // Create the final lambda expression
            var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression, parameter);

            return await _dbSet.AnyAsync(lambda);
        }

        public async Task<T?> GetBaseCurrencyAsync()
        {
            return await _dbSet.FirstOrDefaultAsync(e => EF.Property<bool>(e, "IsBaseCurrency"));
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _dbSet.FindAsync(id) is not null;

        public Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            _context.Entry(entity).State = EntityState.Modified;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }
    }
}
