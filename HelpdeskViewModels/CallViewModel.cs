using HelpdeskDAL;
using System.Diagnostics;
using System.Reflection;

namespace HelpdeskViewModels
{/// <summary>
 /// ViewModel for the Call entity, encapsulating data for presentation and handling interactions.
 /// Provides methods to perform CRUD operations via the DAO.
 /// </summary>
    public class CallViewModel
    {
        private readonly CallDAO _dao;
        // Properties representing Call data and related details.
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int ProblemId { get; set; }
        public string? EmployeeName { get; set; }
        public string? ProblemDescription { get; set; }
        public string? TechName { get; set; }
        public int TechId { get; set; }
        public DateTime DateOpened { get; set; }
        public DateTime? DateClosed { get; set; }
        public bool OpenStatus { get; set; }
        public string? Notes { get; set; }
        public string? Timer { get; set; }
        /// <summary>
        /// Constructor initializes the DAO for Call entity operations.
        /// </summary>
        public CallViewModel()
        {
            _dao = new CallDAO();
        }
        /// <summary>
        /// Retrieves a Call entity by its ID and populates the ViewModel properties.
        /// </summary>
        public async Task GetById()
        {
            try
            {
                Call? call = await _dao.GetById(Id);
                if (call == null)
                {
                    throw new NullReferenceException("Call not found");
                }
                // Populate ViewModel properties with Call entity data.
                // First handle non-navigation properties
                Id = call.Id;
                EmployeeId = call.EmployeeId;
                ProblemId = call.ProblemId;
                TechId = call.TechId;
                DateOpened = call.DateOpened;
                DateClosed = call.DateClosed;
                OpenStatus = call.OpenStatus;
                Notes = call.Notes;
                Timer = call.Timer != null ? Convert.ToBase64String(call.Timer) : null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
        }
        /// <summary>
        /// Retrieves all Call entities and converts them to a list of ViewModels.
        /// </summary>
        /// <returns>A list of CallViewModels representing all calls.</returns>
        public async Task<List<CallViewModel>> GetAll()
        {
            List<CallViewModel> allViewModels = new();
            try
            {// Retrieve all Call entities from the DAO.
                List<Call> allCalls = await _dao.GetAll();
                // Convert each Call entity to a CallViewModel.
                foreach (Call call in allCalls)
                {
                    CallViewModel callVM = new()
                    {
                        Id = call.Id,
                        EmployeeId = call.EmployeeId,
                        ProblemId = call.ProblemId,
                        EmployeeName =call.Employee.LastName,
                        ProblemDescription = call.Problem.Description,
                        TechName = call.Tech.LastName,
                        TechId = call.TechId,
                        DateOpened = call.DateOpened,
                        DateClosed = call.DateClosed,
                        OpenStatus = call.OpenStatus,
                        Notes = call.Notes,
                        Timer = Convert.ToBase64String(call.Timer!)
                    };
                    allViewModels.Add(callVM);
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
        /// <summary>
        /// Adds a new Call entity using the data in the ViewModel.
        /// </summary>
        public async Task Add()
        {
            try
            {
                Call call = new()
                {
                    EmployeeId = EmployeeId,
                    ProblemId = ProblemId,
                    TechId = TechId,
                    DateOpened = DateOpened,
                    DateClosed = DateClosed,
                    OpenStatus = OpenStatus,
                    Notes = Notes
                };
                // Add the new Call and update the ViewModel with its ID.
                Id = await _dao.Add(call);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
        }
        /// <summary>
        /// Updates an existing Call entity with the data in the ViewModel.
        /// </summary>
        /// <returns>The update status as an integer.</returns>
        public async Task<int> Update()
        {
            try
            {
                Call call = new()
                {
                    Id = Id,
                    EmployeeId = EmployeeId,
                    ProblemId = ProblemId,
                    TechId = TechId,
                    DateOpened = DateOpened,
                    DateClosed = DateClosed,
                    OpenStatus = OpenStatus,
                    Notes = Notes,
                    Timer = Convert.FromBase64String(Timer!)
                };
                // Perform the update and return the status.
                UpdateStatus status = await _dao.Update(call);
                return Convert.ToInt16(status);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
        }
        /// <summary>
        /// Deletes a Call entity by its ID.
        /// </summary>
        /// <returns>The number of rows affected by the delete operation.</returns>
        public async Task<int> Delete()
        {
            try
            {    // Perform the deletion via the DAO.
                return await _dao.Delete(Id);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
        }
    }
}