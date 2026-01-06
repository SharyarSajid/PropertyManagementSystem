/*using Microsoft.AspNetCore.Mvc;
using PropertyManagementSystem.Data;
using PropertyManagementSystem.Models;


namespace PropertyManagementSystem.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Payment()
        {
            try
            {
                return View();

            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while loading the payment page.");
                return View();

            }
        }


        [HttpPost]
        public IActionResult Payment(Payment model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Payment.Add(model);
                    _context.SaveChanges();

                    model = new Payment();


                    return RedirectToAction("Payment");

                }

                return View(model);

            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while processing your payment.");
                return View();

            }
        }
*/


using Microsoft.AspNetCore.Mvc;
using PropertyManagementSystem.Data;
using PropertyManagementSystem.Models;

namespace PropertyManagementSystem.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PaymentController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public IActionResult Payment()
        {
            return View();
        }

       
        [HttpPost]
        public IActionResult Payment(Payment model) 
        {
            
            var uploadedFile = HttpContext.Request.Form.Files.GetFile("UploadedDocument");

            try
            {
                
                
                if (ModelState.IsValid)
                {
                   
                    if (uploadedFile != null && uploadedFile.Length > 0) 
                    {
                        var fileName = Path.GetFileNameWithoutExtension(uploadedFile.FileName);
                        var extension = Path.GetExtension(uploadedFile.FileName);
                        var newFileName = fileName + DateTime.Now.ToString("yyyyMMddHHmmss") + extension;

                       
                        var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "documents", newFileName);

                        
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            uploadedFile.CopyTo(stream);
                        }

                        
                        model.UploadedDocumentPath = newFileName; 
                    }
                    else
                    {
                        
                        model.UploadedDocumentPath = null;
                    }

                    // Add the payment record to the database
                    _context.Payment.Add(model);
                    _context.SaveChanges();

                    return RedirectToAction("Payment");
                }

                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while processing your payment. Error: " + ex.Message);
                return View(model);
            }
        }


        // GET: Payment List
        [HttpGet]
        public IActionResult PaymentList()
        {
            var payments = _context.Payment.ToList(); 
            return View(payments); 
        }

    }
}
