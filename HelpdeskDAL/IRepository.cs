using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace HelpdeskDAL
{
    // Generic interface defining standard data access operations
    // T represents the entity type that will be managed by implementing classes
    public interface IRepository<T>
    {
        // Retrieves all entities of type T
        Task<List<T>> GetAll();

        // Retrieves entities that match a specified condition
        Task<List<T>> GetSome(Expression<Func<T, bool>> match);

        // Retrieves single entity matching condition, or null if none found
        Task<T?> GetOne(Expression<Func<T, bool>> match);

        // Adds a new entity and returns the added entity
        Task<T> Add(T entity);

        // Updates existing entity, returns status of operation
        Task<UpdateStatus> Update(T enity);

        // Deletes entity by ID, returns number of affected rows
        Task<int> Delete(int i);
    }
}