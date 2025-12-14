using EmployeePortalWeb.Data;
using EmployeePortalWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeePortalWeb.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        public EmployeesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public ApplicationDbContext DbContext { get; }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(AddEmployeeViewModel viewModel)
        {
            return View();
        }

    }
}
