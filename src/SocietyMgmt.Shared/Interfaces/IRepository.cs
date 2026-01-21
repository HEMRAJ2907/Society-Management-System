using System.Linq.Expressions;
using SocietyMgmt.Shared.Entities;

namespace SocietyMgmt.Shared.Interfaces;

/// <summary>
/// Generic repository interface for common CRUD operations.
/// Provides a consistent data access pattern across all entities.
/// </summary>
/// <typeparam name="T">Entity type that inherits from BaseEntity</typeparam>
public interface IRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Get entity by ID
    /// </summary>
    /// <param name="id">Entity ID</param>
    /// <returns>Entity or null if not found</returns>
    Task<T?> GetByIdAsync(Guid id);

    /// <summary>
    /// Get all entities
    /// </summary>
    /// <returns>List of all entities</returns>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Get all entities that are not deleted (soft delete aware)
    /// </summary>
    /// <returns>List of active entities</returns>
    Task<IEnumerable<T>> GetAllActiveAsync();

    /// <summary>
    /// Find entities matching a predicate
    /// </summary>
    /// <param name="predicate">Filter expression</param>
    /// <returns>List of matching entities</returns>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Find a single entity matching a predicate
    /// </summary>
    /// <param name="predicate">Filter expression</param>
    /// <returns>Entity or null if not found</returns>
    Task<T?> FindSingleAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Check if any entity matches the predicate
    /// </summary>
    /// <param name="predicate">Filter expression</param>
    /// <returns>True if any entity matches</returns>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Get count of entities matching predicate
    /// </summary>
    /// <param name="predicate">Filter expression</param>
    /// <returns>Count of matching entities</returns>
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

    /// <summary>
    /// Add a new entity
    /// </summary>
    /// <param name="entity">Entity to add</param>
    /// <returns>Added entity</returns>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Add multiple entities
    /// </summary>
    /// <param name="entities">Entities to add</param>
    Task AddRangeAsync(IEnumerable<T> entities);

    /// <summary>
    /// Update an existing entity
    /// </summary>
    /// <param name="entity">Entity to update</param>
    void Update(T entity);

    /// <summary>
    /// Remove an entity (hard delete)
    /// </summary>
    /// <param name="entity">Entity to remove</param>
    void Remove(T entity);

    /// <summary>
    /// Soft delete an entity
    /// </summary>
    /// <param name="entity">Entity to soft delete</param>
    /// <param name="deletedBy">User ID who performed the deletion</param>
    void SoftDelete(T entity, Guid? deletedBy = null);

    /// <summary>
    /// Restore a soft deleted entity
    /// </summary>
    /// <param name="entity">Entity to restore</param>
    void Restore(T entity);

    /// <summary>
    /// Get queryable for custom queries
    /// </summary>
    /// <returns>IQueryable for custom queries</returns>
    IQueryable<T> Query();
}
