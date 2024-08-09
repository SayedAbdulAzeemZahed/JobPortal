using JobPortal.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using JobPortal.Data;

namespace JobPortal.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewData["BodyClass"] = "landing-page";
            return View();
        }

        [AllowAnonymous]
        public IActionResult About()
        {
            ViewData["BodyClass"] = "inner-page";
            return View();
        }

        [AllowAnonymous]
        public IActionResult Contact()
        {
            ViewData["BodyClass"] = "inner-page";
            return View();
        }

        public IActionResult Privacy()
        {
            ViewData["BodyClass"] = "inner-page";
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Contact(Message message)
        {
            if ( ModelState.IsValid )
            {
                message.DateSent = DateTime.Now; // Set the current date and time
                _context.Messages.Add(message);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Your message has been sent successfully!";
                return RedirectToAction(nameof(Contact));
            }

            return View(message);
        }


        [ResponseCache(Duration = 0 , Location = ResponseCacheLocation.None , NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}


