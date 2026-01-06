using Microsoft.AspNetCore.Mvc;
using PropertyManagementSystem.Data;
using PropertyManagementSystem.Models;


namespace PropertyManagementSystem.Controllers
{
    public class PropertyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PropertyController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Property()
        {
            try
            {

                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while loading the property page.");
                return View();

            }
        }


            


        [HttpPost]
       public IActionResult Property( Property model)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    _context.Property.Add(model);
                    _context.SaveChanges();

                    model = new Property();

                    return RedirectToAction("Property");

                }
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while saving the property.");
                return View();

            }

            }

    }
}
