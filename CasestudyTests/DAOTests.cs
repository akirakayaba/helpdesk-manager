using HelpdeskDAL;
using System.Diagnostics;
using System.Reflection;
using Xunit.Abstractions;

namespace CasestudyTests
{
    public class DAOTests
    {
        private readonly ITestOutputHelper output;
        public DAOTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
        public async Task Employee_GetByEmailTest()
        {
            EmployeeDAO dao = new();
            Employee selectedEmployee = await dao.GetByEmail("bs@abc.com");
            Assert.NotNull(selectedEmployee);
        }

        [Fact]
        public async Task Employee_GetByIdTest()
        {
            EmployeeDAO dao = new();
            Employee selectedEmployee = await dao.GetById(1);
            Assert.NotNull(selectedEmployee);
        }

        [Fact]
        public async Task Employee_GetAllTest()
        {
            EmployeeDAO dao = new();
            List<Employee> allemployee = await dao.GetAll();
            Assert.True(allemployee.Count > 0);
        }

        [Fact]
        public async Task Employee_AddTest()
        {
            EmployeeDAO dao = new();
            Employee newEmployee = new Employee()
            {
                FirstName = "Rahul",
                LastName = "K_A",
                PhoneNo = "555-555-5555",
                Title = "Mr.",
                DepartmentId = 100,
                Email = "rka@abc.com"
            };
            Assert.True(await dao.Add(newEmployee) > 0);
        }

        [Fact]
        public async Task Employee_UpdateTest()
        {
            EmployeeDAO dao = new();
            Employee? employeeForUpdate = await dao.GetByEmail("rka@abc.com");
            if (employeeForUpdate != null)
            {
                string oldPhoneNo = employeeForUpdate.PhoneNo!;
                string newPhoneNo = oldPhoneNo == "519-555-1234" ? "555-555-5555" : "519-555-1234";
                employeeForUpdate!.PhoneNo = newPhoneNo;
                Assert.True(await dao.Update(employeeForUpdate!) == UpdateStatus.Ok);
            }
           
        }

        [Fact]
        public async Task Employee_DeleteTest()
        {
            HelpdeskContext _db = new();
            EmployeeDAO dao = new();

            Employee? selectedEmployee = await dao.GetByEmail("rka@abc.com");
            if (selectedEmployee != null)
            {
                _db.Employees.Remove(selectedEmployee);
                Assert.True(await _db.SaveChangesAsync() == 1); // # of rows deleted
            }
            else
            {
                Assert.True(false);
            }
        }

        [Fact]
        public async Task Student_GetByPhoneNumber()
        {
            EmployeeDAO dao = new();
            Employee selectedEmployee = await dao.GetByPhoneNumber("(555) 555-5555");
            Assert.NotNull(selectedEmployee);
        }
        [Fact]
        public async Task Employee_ConcurrencyTest()
        {
            EmployeeDAO dao1 = new();
            EmployeeDAO dao2 = new();
            Employee EmployeeForUpdate1 = await dao1.GetByEmail("rka@abc.com");
            Employee EmployeeForUpdate2 = await dao2.GetByEmail("rka@abc.com");
            if (EmployeeForUpdate1 != null)
            {
                string? oldPhoneNo = EmployeeForUpdate1.PhoneNo;
                string? newPhoneNo = oldPhoneNo == "519-555-1234" ? "555-555-5555" : "519-555-1234";
                EmployeeForUpdate1.PhoneNo = newPhoneNo;
                if (await dao1.Update(EmployeeForUpdate1) == UpdateStatus.Ok)
                {
                    // need to change the phone # to something else
                    EmployeeForUpdate2.PhoneNo = "666-666-6668";
                    Assert.True(await dao2.Update(EmployeeForUpdate2) == UpdateStatus.Stale);
                }
                else
                    Assert.True(false); // first update failed
            }
            else
                Assert.True(false); // didn't find student 1
        }
        [Fact]
        public async Task Employee_LoadPicsTest()
        {
            {
                picsUtility util = new();
                Assert.True(await util.AddEmployeePicsToDb());
            }
        }

        [Fact]
        public async Task Employee_ComprehensiveTest()
        {
            EmployeeDAO dao = new();
            Employee newEmployee = new()
            {
                FirstName = "Joe",
                LastName = "Smith",
                PhoneNo = "(555)555-1234",
                Title = "Mr.",
                DepartmentId = 100,
                Email = "js@abc.com"
            };

            int newEmployeeId = await dao.Add(newEmployee);
            output.WriteLine("New Employee Generated - Id = " + newEmployeeId);

            newEmployee = await dao.GetById(newEmployeeId);
            byte[] oldtimer = newEmployee.Timer!;
            output.WriteLine("New Employee " + newEmployee.Id + " Retrieved");

            newEmployee.PhoneNo = "(555)555-1233";
            if (await dao.Update(newEmployee) == UpdateStatus.Ok)
            {
                output.WriteLine("Employee " + newEmployeeId + " phone# was updated to - " + newEmployee.PhoneNo);
            }
            else
            {
                output.WriteLine("Employee " + newEmployeeId + " phone# was not updated!");
            }

            newEmployee.Timer = oldtimer;
            newEmployee.PhoneNo = "doesn't matter data is stale now";
            if (await dao.Update(newEmployee) == UpdateStatus.Stale)
            {
                output.WriteLine("Employee " + newEmployeeId + " was not updated due to stale data");
            }

            dao = new();
            await dao.GetById(newEmployeeId);
            if (await dao.Delete(newEmployeeId) == 1)
            {
                output.WriteLine("Employee " + newEmployeeId + " was deleted!");
            }
            else
            {
                output.WriteLine("Employee " + newEmployeeId + " was not deleted");
            }

            Assert.Null(await dao.GetById(newEmployeeId));
        }

        [Fact]
        public async Task Call_ComprehensiveTest()
        {
            CallDAO dao = new();
            EmployeeDAO empDao = new();
            ProblemDAO pdao = new();

            Employee caller = await empDao.GetByLastname("krishna");

            Employee tech = await empDao.GetByLastname("Burner");

            Problem badDrive = await pdao.GetByDescription("Hard Drive Failure");

            Call newCall = new()
            {
                EmployeeId = caller.Id,
                TechId = tech.Id,
                ProblemId = badDrive.Id,
                DateOpened = DateTime.Now,
                DateClosed = null,
                OpenStatus = true,
                Notes = caller.LastName + "'s drive is shot, " + tech.LastName + " to fix it"
            };

            int newCallId = await dao.Add(newCall);
            output.WriteLine("New Call Generated - Id = " + newCallId);

            Call retrievedCall = await dao.GetById(newCallId);
            byte[] oldTimer = retrievedCall.Timer!;
            output.WriteLine("New Call Retrieved");

            retrievedCall.Notes += "\n Ordered new drive!";
            if (await dao.Update(retrievedCall) == UpdateStatus.Ok)
            {
                output.WriteLine("Call was updated "+retrievedCall.Notes);
            }
            else
            {
                output.WriteLine("Call was not updated!");
            }

            retrievedCall.Timer = oldTimer; 
            retrievedCall.Notes = "This update should fail due to stale data";
            if (await dao.Update(retrievedCall) == UpdateStatus.Stale)
            {
                output.WriteLine("Call was not updated due to stale data");
            }

            dao = new();
            if (await dao.Delete(newCallId) == 1)
            {
                output.WriteLine("Call was deleted!");
            }
            else
            {
                output.WriteLine("Call was not deleted");
            }

            Assert.Null(await dao.GetById(newCallId));
        }
    }
}