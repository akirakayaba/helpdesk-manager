using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HelpdeskDAL
{
    // Generic repository class that implements data access operations for any entity type
    // that inherits from HelpdeskEntity. Uses Entity Framework Core for database operations.
    public class HelpdeskRepository<T> : IRepository<T> where T : HelpdeskEntity
    {
        // Database context instance for Entity Framework operations
        readonly private HelpdeskContext _db;

        // Constructor - initializes database context
        public HelpdeskRepository()
        {
            _db = new HelpdeskContext();
        }

        // Retrieves all entities of type T from the database
        public async Task<List<T>> GetAll()
        {
            return await _db.Set<T>().ToListAsync();
        }

        // Retrieves entities that match the specified condition
        public async Task<List<T>> GetSome(Expression<Func<T, bool>> match)
        {
            return await _db.Set<T>().Where(match).ToListAsync();
        }

        // Retrieves first entity matching the condition, or null if none found
        public async Task<T?> GetOne(Expression<Func<T, bool>> match)
        {
            return await _db.Set<T>().FirstOrDefaultAsync(match);
        }

        // Adds new entity to database and returns the added entity
        public async Task<T> Add(T entity)
        {
            _db.Set<T>().Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        // Updates existing entity with optimistic concurrency check
        // Returns status: Ok for success, Stale for concurrency conflict, Failed for other errors
        public async Task<UpdateStatus> Update(T updatedEntity)
        {
            UpdateStatus operationStatus = UpdateStatus.Failed;
            try
            {
                T? currentEntity = await GetOne(ent => ent.Id == updatedEntity.Id);
                _db.Entry(currentEntity!).OriginalValues["Timer"] = updatedEntity.Timer;
                _db.Entry(currentEntity!).CurrentValues.SetValues(updatedEntity);
                if (await _db.SaveChangesAsync() == 1) // should throw exception if stale;
                    operationStatus = UpdateStatus.Ok;
            }
            catch (DbUpdateConcurrencyException dbx)
            {
                operationStatus = UpdateStatus.Stale;
                Console.WriteLine("Problem in " + MethodBase.GetCurrentMethod()!.Name + dbx.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Problem in " + MethodBase.GetCurrentMethod()!.Name + ex.Message);
            }
            return operationStatus;
        }

        // Deletes entity by ID and returns number of affected rows
        public async Task<int> Delete(int id)
        {
            T? currentEntity = await GetOne(ent => ent.Id == id);
            _db.Set<T>().Remove(currentEntity!);
            return _db.SaveChanges();
        }
    }
}