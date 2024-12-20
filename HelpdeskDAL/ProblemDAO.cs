using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Reflection;

namespace HelpdeskDAL
{
    /// Data Access Object (DAO) class for managing Problem entities.
    /// Provides methods for retrieving Problem data from the repository.
    public class ProblemDAO
    {// Repository interface for accessing Problem entities.
        readonly IRepository<Problem> _repo;
        /// Constructor initializes the repository for Problem entities.
        public ProblemDAO()
        {
            _repo = new HelpdeskRepository<Problem>();
        }
        /// <summary>
        /// Retrieves a Problem entity by its description.
        /// </summary>
        /// <param name="description">The description of the Problem to retrieve.</param>
        /// <returns>The Problem entity with the specified description.</returns>
        /// <exception cref="Exception">Throws an exception if an error occurs during retrieval
        public async Task<Problem> GetByDescription(string description)
        {
            Problem? selectedProblem;
            try
            {// Fetch the problem matching the given description.
                selectedProblem = await _repo.GetOne(prob => prob.Description == description);
            }
            catch (Exception ex)
            { // Log the error details to the debug output.
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }// Return the fetched problem.
            return selectedProblem!;
        }
        /// <summary>
        /// Retrieves all Problem entities from the repository.
        /// </summary>
        /// <returns>A list of all Problem entities.</returns>
        /// <exception cref="Exception">Throws an exception if an error occurs during retrieval.</exception>
        public async Task<List<Problem>> GetAll()
        {
            List<Problem> allProblems;
            try
            {
                allProblems = await _repo.GetAll();
            }
            catch (Exception ex)
            {// Log the error details to the debug output.
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }// Return the list of all problems.
            return allProblems;
        }
    }
}