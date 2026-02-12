using LetEmp_FirstProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace LetEmp_FirstProject.Controllers
{
    public class ContactController : Controller
    {
        // GET
        public IActionResult Index()
        {
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Contact model)
        {
            if (ModelState.IsValid)
            {
             
                ViewBag.Message = "Thank you for contacting us!";

                ModelState.Clear();
                return View();
            }
            return View(model);
        }
    }
}
