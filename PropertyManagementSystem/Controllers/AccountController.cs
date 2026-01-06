using Microsoft.AspNetCore.Mvc;
using PropertyManagementSystem.Data;
using PropertyManagementSystem.Models;



namespace PropertyManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }



        [HttpGet]
        public IActionResult Signup()
        {
            try
            {
                return View();
            }
            catch (Exception ex) 
            {
                ModelState.AddModelError(string.Empty, "An error occurred while loading the signup page.");
                return View();
            }






            }

        [HttpPost]
        public IActionResult Signup(Signup model)
        {
            try
            {

                if (ModelState.IsValid)
                {

                    _context.Signup.Add(model);
                    _context.SaveChanges();

                    return RedirectToAction("Login");
                }

                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while processing your signup.");
                return View();

            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            try
            {
                return View();
            }
            catch(Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while loading the login page.");
                return View();
            }
            
        }



        [HttpPost]
        public IActionResult Login(Login model)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var user = _context.Signup
                        .SingleOrDefault(u => u.Email == model.Email && u.Password == model.Password);

                    if (user == null)
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        return View(model);
                    }


                    return RedirectToAction("Dashboard", "Dashboard");
                }

                return View(model);

            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while processing your login.");
                return View();

            }
        }



        public IActionResult Logout()
        {
            try
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while logging out.");
                return View();

            }
        }


    }
}