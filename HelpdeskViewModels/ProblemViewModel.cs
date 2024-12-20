using HelpdeskDAL;
using System.Diagnostics;
using System.Reflection;

namespace HelpdeskViewModels
{ /// <summary>
  /// ViewModel for the Problem entity, encapsulating data for presentation and interaction.
  /// Provides methods to retrieve Problem data via the DAO.
  /// </summary>
    public class ProblemViewModel
    {
        private readonly ProblemDAO _dao;
        // Properties representing Problem data.
        public int Id { get; set; }
        public string? Description { get; set; }
        public string? Timer { get; set; }
        /// <summary>
        /// Constructor initializes the DAO for Problem entity operations.
        /// </summary>
        public ProblemViewModel()
        {
            _dao = new ProblemDAO();
        }
        /// <summary>
        /// Retrieves a Problem entity by its description and updates the ViewModel properties.
        /// </summary>
        /// <returns>The retrieved Problem entity.</returns>
        public async Task<Problem> GetByDescription()
        {
            try
            { // Fetch the Problem entity matching the description.
                Problem problem = await _dao.GetByDescription(Description!);
                // Update the ViewModel properties with the retrieved data.
                Id = problem.Id;
                Description = problem.Description;
                Timer = Convert.ToBase64String(problem.Timer!);
                return problem;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
        }
        /// <summary>
        /// Retrieves all Problem entities and converts them to a list of ViewModels.
        /// </summary>
        /// <returns>A list of ProblemViewModels representing all problems.</returns>
        public async Task<List<ProblemViewModel>> GetAll()
        {
            List<ProblemViewModel> allViewModels = new();
            try
            { // Retrieve all Problem entities from the DAO.
                List<Problem> allProblems = await _dao.GetAll(); 
                // Convert each Problem entity to a ProblemViewModel.
                foreach (Problem prob in allProblems)
                {
                    ProblemViewModel problemVM = new()
                    {
                        Id = prob.Id,
                        Description = prob.Description,
                        Timer = Convert.ToBase64String(prob.Timer!)
                    };
                    allViewModels.Add(problemVM);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return allViewModels;
        }
    }
}