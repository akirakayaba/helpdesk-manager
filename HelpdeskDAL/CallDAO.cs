using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Reflection;

namespace HelpdeskDAL
{ /// <summary>
  /// Data Access Object (DAO) for managing Call entities.
  /// Provides CRUD operations for Call data.
  /// </summary>
    public class CallDAO
    { // Repository interface for accessing Call entities.
        readonly IRepository<Call> _repo;
        /// <summary>
        /// Initializes a new instance of the CallDAO class with a repository implementation.
        /// </summary>
        public CallDAO()
        {
            _repo = new HelpdeskRepository<Call>();
        }
        /// <summary>
        /// Retrieves a Call entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the Call to retrieve.</param>
        /// <returns>The Call entity with the specified ID.</returns>
        public async Task<Call> GetById(int id)
        {
            Call? selectedCall;
            try
            {  // Fetch the call matching the given ID.
                selectedCall = await _repo.GetOne(call => call.Id == id);
            }
            catch (Exception ex)
            {// Log the error details for debugging.
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return selectedCall!;
        }
        /// <summary>
        /// Retrieves all Call entities from the database.
        /// </summary>
        /// <returns>A list of all Call entities.</returns>
        public async Task<List<Call>> GetAll()
        {
            List<Call> allCalls;
            try
            { // Fetch all Call entities from the repository.
                allCalls = await _repo.GetAll();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return allCalls;
        }
        /// <summary>
        /// Adds a new Call entity to the database.
        /// </summary>
        /// <param name="newCall">The new Call entity to add.</param>
        /// <returns>The ID of the newly added Call.</returns>
        public async Task<int> Add(Call newCall)
        {
            try
            { // Add the new Call entity to the repository.
                newCall = await _repo.Add(newCall);
            }
            catch (Exception ex)
            { // Log the error details for debugging.
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return newCall.Id;
        }
        /// <summary>
        /// Updates an existing Call entity in the database.
        /// </summary>
        /// <param name="updatedCall">The updated Call entity.</param>
        /// <returns>The status of the update operation.</returns>
        public async Task<UpdateStatus> Update(Call updatedCall)
        {
            UpdateStatus status;
            try
            { // Update the existing Call entity in the repository.
                status = await _repo.Update(updatedCall);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return status;
        }
        /// <summary>
        /// Deletes a Call entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the Call to delete.</param>
        /// <returns>The number of rows affected by the deletion.</returns>
        public async Task<int> Delete(int id)
        {
            int callsDeleted = -1;
            try
            {// Delete the Call entity with the specified ID from the repository.
                callsDeleted = await _repo.Delete(id);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return callsDeleted;
        }
    }
}