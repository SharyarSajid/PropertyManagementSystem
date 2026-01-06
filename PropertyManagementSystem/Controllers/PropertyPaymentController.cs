using Microsoft.AspNetCore.Mvc;
using PropertyManagementSystem.Data;
using PropertyManagementSystem.Models;

namespace PropertyManagementSystem.Controllers
{
    public class PropertyPaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PropertyPaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public IActionResult DisplayData()
        {
            return View(new PropertyPaymentViewModel());  
        }


        [HttpPost]
        public IActionResult DisplayData(string searchName)
        {
            
            if (string.IsNullOrEmpty(searchName))
            {
                ViewBag.Message = "Please enter a buyer name to search.";
                return View(new PropertyPaymentViewModel());
            }

           
            var property = _context.Property.FirstOrDefault(p => p.BuyerName == searchName);

            
            var payment = _context.Payment.FirstOrDefault(p => p.BuyerName == searchName);

            
            if (property == null && payment == null)
            {
                
                ViewBag.Message = $"Buyer named '{searchName}' record not found.";
                return View(new PropertyPaymentViewModel());
            }

           
            var viewModel = new PropertyPaymentViewModel
            {
                Property = property,
                Payment = payment
            };

            return View(viewModel);
        }



    }

}
