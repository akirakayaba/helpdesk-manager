using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Reflection;

namespace HelpdeskDAL
{
    // Data Access Object class handling database operations for Employee entities
    public class EmployeeDAO
    {
        // Repository interface for Employee operations
        readonly IRepository<Employee> _repo;

        // Constructor - initializes the Employee repository
        public EmployeeDAO()
        {
            _repo = new HelpdeskRepository<Employee>();
        }

        // Retrieves an employee by their email address
        // Returns null if no matching employee is found
        public async Task<Employee> GetByEmail(string email)
        {
            Employee? selectedEmployee;
            try
            {
                selectedEmployee = await _repo.GetOne(emp => emp.Email == email);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return selectedEmployee!;
        }

        // Retrieves an employee by their ID
        // Returns null if no matching employee is found
        public async Task<Employee> GetById(int id)
        {
            Employee? selectedEmployee;
            try
            {
                selectedEmployee = await _repo.GetOne(emp => emp.Id == id);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return selectedEmployee!;
        }

        // Retrieves all employees from the database
        public async Task<List<Employee>> GetAll()
        {
            List<Employee> allemployee;
            try
            {
                allemployee = await _repo.GetAll();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return allemployee;
        }

        // Adds a new employee to the database
        // Returns the ID of the newly added employee
        public async Task<int> Add(Employee newEmployee)
        {
            try
            {
                HelpdeskContext _db = new();
                await _repo.Add(newEmployee);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return newEmployee.Id;
        }

        // Updates an existing employee's information
        // Returns the status of the update operation
        public async Task<UpdateStatus> Update(Employee updatedEmployee)
        {
            UpdateStatus status;
            try
            {
                status = await _repo.Update(updatedEmployee);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return status;
        }

        // Deletes an employee by their ID
        // Returns the number of employees deleted (-1 if operation fails)
        public async Task<int> Delete(int? id)
        {
            int employeesDeleted = -1;
            try
            {
                employeesDeleted = await _repo.Delete((int)id!);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return employeesDeleted;
        }

        // Retrieves an employee by their phone number
        // Returns null if no matching employee is found
        public async Task<Employee> GetByPhoneNumber(string PhoneNo)
        {
            Employee? selectedEmployee;
            try
            {
                HelpdeskContext _db = new();
                selectedEmployee = await _repo.GetOne(emp => emp.PhoneNo == PhoneNo);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
             MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return selectedEmployee!;
        }

        public async Task<Employee> GetByLastname(string lastname)
        {
            Employee? selectedEmployee;
            try
            {
                selectedEmployee = await _repo.GetOne(emp => emp.LastName == lastname);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Problem in " + GetType().Name + " " +
                MethodBase.GetCurrentMethod()!.Name + " " + ex.Message);
                throw;
            }
            return selectedEmployee!;
        }
    }
}