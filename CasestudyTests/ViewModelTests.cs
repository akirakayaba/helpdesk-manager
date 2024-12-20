using HelpdeskDAL;
using HelpdeskViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace CaseStudyTest
{
    public class ViewModelTests
    {
        private readonly ITestOutputHelper output;
        public ViewModelTests(ITestOutputHelper output)
        {
            this.output = output;
        }
        [Fact]
        public async Task Employee_GetByEmailTest()
        {
            EmployeeViewModel vm = new() { Email = "bs@abc.com" };
            await vm.GetByEmail();
            Assert.NotNull(vm.Firstname);
        }

        [Fact]
        public async Task Employee_GetByIdTest()
        {
            EmployeeViewModel vm = new() { Id = 10 };
            await vm.GetById();
            Assert.NotNull(vm.Firstname);
        }

        [Fact]
        public async Task Employee_GetAll()
        {
            List<EmployeeViewModel> allEmployeeVms;
            EmployeeViewModel vm = new();
            allEmployeeVms = await vm.GetAll();
            Assert.True(allEmployeeVms.Count > 0);
        }
        
        [Fact]
        public async Task Employee_Add()
        {
            EmployeeViewModel vm;
            vm = new()
            {
                Title = "Mr.",
                Firstname = "Rahul",
                Lastname = "K_A",
                Email = "rka@abc.com",
                Phoneno = "(519) 277-1234",
                DepartmentId = 100 
            };
            await vm.Add();
            Assert.True(vm.Id > 0);
        }

        [Fact]
        public async Task Employee_UpdateTest()
        {
            EmployeeViewModel vm = new() { Phoneno = "(519) 277-1234" };
            await vm.GetByPhoneNumber(); 
            vm.Email = vm.Email == "rka@abc.com" ? "RKA@abc.com" : "rka@abc.com";
            Assert.True(await vm.Update() == 1);
        }

        [Fact]
        public async Task Employee_Delete()
        {
            EmployeeViewModel vm = new() { Email = "rka@abc.com" };
            await vm.GetByEmail(); 
            Assert.True(await vm.Delete() == 1); 

        }

        [Fact]
        public async Task Employee_GetByPhoneNumber()
        {
            EmployeeViewModel vm = new() { Phoneno = "(519) 277-1234" };
            await vm.GetByPhoneNumber();
            Assert.NotNull(vm.Firstname);
        }

        [Fact]
        public async Task Employee_ComprehensiveVMTest()
        {
            EmployeeViewModel evm = new()
            {
                Title = "Mr.",
                Firstname = "Some",
                Lastname = "Employee",
                Email = "some@abc.com",
                Phoneno = "(777)777-7777",
                DepartmentId = 100 // ensure department id is in Departments table
            };
            await evm.Add();
            output.WriteLine("New Employee Added - Id = " + evm.Id);
            int? id = evm.Id; // need id for delete later
            await evm.GetById();
            output.WriteLine("New Employee " + id + " Retrieved");
            evm.Phoneno = "(555)555-1233";
            if (await evm.Update() == 1)
            {
                output.WriteLine("Employee " + id + " phone# was updated to - " +
               evm.Phoneno);
            }
            else
            {
                output.WriteLine("Employee " + id + " phone# was not updated!");
            }
            evm.Phoneno = "Another change that should not work";
            if (await evm.Update() == -2)
            {
                output.WriteLine("Employee " + id + " was not updated due to stale data");
            }
            evm = new EmployeeViewModel
            {
                Id = id
            };
            // need to reset because of concurrency error
            await evm.GetById();
            if (await evm.Delete() == 1)
            {
                output.WriteLine("Employee " + id + " was deleted!");
            }
            else
            {
                output.WriteLine("Employee " + id + " was not deleted");
            }
            // should throw expected exception
            Task<NullReferenceException> ex = Assert.ThrowsAsync<NullReferenceException>(async ()
           => await evm.GetById());
        }

        [Fact]
        public async Task Call_ComprehensiveVMTest()
        {
            try
            {
                EmployeeViewModel callerVm = new() { Lastname = "krishna" }; 
                await callerVm.GetByLastname();
                
                EmployeeViewModel techVm = new() { Lastname = "Burner" };
                await techVm.GetByLastname();

                
                ProblemViewModel problemVm = new();

                problemVm.Description = "Memory Upgrade";
                Problem memoryProblem = await problemVm.GetByDescription();

                
                CallViewModel cvm = new()
                {
                    EmployeeId = callerVm.Id!.Value,
                    TechId = techVm.Id!.Value,
                    ProblemId = memoryProblem.Id,
                    DateOpened = DateTime.Now,
                    DateClosed = null,
                    OpenStatus = true,
                    Notes = callerVm.Lastname + " has bad RAM, " + techVm.Lastname +" to fix it"
                };

                
                await cvm.Add();
                output.WriteLine("New Call Added - Id = " + cvm.Id);
                int? id = cvm.Id;                      
                
               
                await cvm.GetById();
                output.WriteLine("New Call Retrieved");

                
                cvm.Notes += "\n Ordered new RAM!";
                if (await cvm.Update() == 1)
                {
                    output.WriteLine("Call was updated " + cvm.Notes);
                }
                else
                {
                    output.WriteLine("Call was not updated!");
                }

                
                cvm.Notes = "This update should fail due to stale data";
                if (await cvm.Update() == -2) 
                {
                    output.WriteLine("Call was not updated data was stale");
                }
                
                cvm = new CallViewModel { Id = id!.Value };
                await cvm.GetById();
                if (await cvm.Delete() == 1)
                {
                    output.WriteLine("Call was deleted!");
                }
                else
                {
                    output.WriteLine("Call was not deleted");
                }

                 Task<NullReferenceException> ex = Assert.ThrowsAsync<NullReferenceException>(async () => await cvm.GetById());
            }
            catch (Exception ex)
            {
                output.WriteLine("Error occurred: " + ex.Message);
                throw;
            }
        }
    }
}