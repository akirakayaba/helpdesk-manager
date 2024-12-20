using HelpdeskDAL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HelpdeskViewModels
{
    // View model class for Department data that handles data transformation between UI and data layer
    public class DepartmentViewModel
    {
        // Data access object for Department operations
        private readonly DepartmentDAO _dao;

        // Department name property
        public string? DepartmentName { get; set; }

        // Concurrency token stored as Base64 string for UI
        public string? Timer { get; set; }

        // Department ID property
        public int? Id { get; set; }

        // Constructor - initializes data access object
        public DepartmentViewModel()
        {
            _dao = new DepartmentDAO();
        }

        // Retrieves all departments and converts them to view models
        // Timer is converted to Base64 string for UI compatibility
        public async Task<List<DepartmentViewModel>> GetAll()
        {
            List<DepartmentViewModel> allVms = new();
            try
            {
                List<Department> allDepartments = await _dao.GetAll();
                foreach (Department dep in allDepartments)
                {
                    DepartmentViewModel depVm = new()
                    {
                        Id = dep.Id,
                        DepartmentName = dep.DepartmentName,
                        Timer = Convert.ToBase64String(dep.Timer!)
                    };
                    allVms.Add(depVm);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return allVms;
        }
    }
}