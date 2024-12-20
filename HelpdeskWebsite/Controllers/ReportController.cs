using Microsoft.AspNetCore.Mvc;
using HelpdeskWebsite.Reports;
using HelpdeskViewModels;

namespace HelpdeskWebsite.Controllers
{
    public class ReportController : Controller
    {
        private readonly IWebHostEnvironment _env;
        public ReportController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [Route("api/employeereport")]
        [HttpGet]
        public async Task<IActionResult> GetEmployeeReport()
        {
            try
            {
                EmployeeReport report = new();
                EmployeeViewModel viewmodel = new();
               
                List<EmployeeViewModel> allEmployees = await viewmodel.GetAll();
                
                await report.GenerateReport(allEmployees, _env.WebRootPath);
                return Ok(new { msg = "Report Generated" });
            }
            catch (Exception)
            {
                // Log the error and return appropriate status
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { msg = "Error generating report" });
            }
        }
        [Route("api/callreport")]
        [HttpGet]
        public async Task<IActionResult> GetCallReport()
        {
            try
            {
                CallReport report = new();
                CallViewModel viewmodel = new();
                List<CallViewModel> allCalls = await viewmodel.GetAll();
                await report.GenerateReport(allCalls, _env.WebRootPath);
                return Ok(new { msg = "Call Report Generated" });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { msg = "Error generating call report" });
            }
        }
    }
}
