using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HelpdeskDAL
{/// Data Access Object (DAO) class for managing Department entities.
 /// Handles database operations and repository interactions for Department records.
 /// Implements the Repository pattern for data access abstraction.
    public class DepartmentDAO
    { /// Repository interface for handling Department entity operations.
      /// Marked as readonly to ensure thread safety and immutability after initialization.
        readonly IRepository<Department> _repo;
        /// Default constructor that initializes the Department repository.
        /// Creates a new instance of HelpdeskRepository<Department> for data access operations
        public DepartmentDAO()
        {
            _repo = new HelpdeskRepository<Department>();
        }

        /// Retrieves all departments from the database asynchronously.
        /// A Task containing a List of all Department entities in the database.
        /// <exception cref="Exception">
        /// Throws and logs any exceptions that occur during the database operation.
        /// Exception details are logged using Debug.WriteLine for troubleshooting.
        /// </exception>
        public async Task<List<Department>> GetAll()
        {
            List<Department> allDepartments;
            try
            {

                allDepartments = await _repo.GetAll();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return allDepartments;
        }
    }
}
