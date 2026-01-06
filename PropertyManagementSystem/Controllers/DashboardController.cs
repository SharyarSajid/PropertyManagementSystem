using Microsoft.AspNetCore.Mvc;
using PropertyManagementSystem.Data;
using PropertyManagementSystem.Models;

namespace PropertyManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Dashboard()
        {

            try
            {

                // Fetch counts for properties and payments
                var totalProperties = _context.Property.Count();
                var totalPayments = _context.Payment.Count();


                // Prepare model for dashboard view
                var model = new Dashboard
                {
                    TotalProperties = totalProperties,
                    TotalPayments = totalPayments,

                };


                return View(model);

            }
            catch (Exception ex)
            {
                
                ModelState.AddModelError(string.Empty, "An error occurred while loading the dashboard.");
                return View();

            }
        }
    }
}