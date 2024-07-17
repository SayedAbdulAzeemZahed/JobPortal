using Microsoft.AspNetCore.Mvc;
using JobPortal.Data;
using JobPortal.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Jobs
        public IActionResult Index()
        {
            ViewData["BodyClass"] = "inner-page";
            var jobs = _context.Jobs
                .Select(j => new JobViewModel
                {
                    Id = j.Id ,
                    Title = j.Title ?? "N/A" ,
                    Description = j.Description ?? "N/A" ,
                    CompanyName = j.CompanyName ?? "N/A" ,
                    Location = j.Location ?? "N/A" ,
                    PostedDate = j.PostedDate.GetValueOrDefault(DateTime.MinValue) ,
                    ExpiryDate = j.ExpiryDate.GetValueOrDefault(DateTime.MinValue) ,
                    JobDescriptionPDF = j.JobDescriptionPDF ?? "No PDF available"
                })
                .ToList();
            return View(jobs);
        }

        // GET: Jobs/Details/5
        public IActionResult Details(int? id)
        {
            ViewData["BodyClass"] = "inner-page";
            if ( id == null )
            {
                return NotFound();
            }

            var job = _context.Jobs
                .Select(j => new JobViewModel
                {
                    Id = j.Id ,
                    Title = j.Title ?? "N/A" ,
                    Description = j.Description ?? "N/A" ,
                    CompanyName = j.CompanyName ?? "N/A" ,
                    Location = j.Location ?? "N/A" ,
                    PostedDate = j.PostedDate.GetValueOrDefault(DateTime.MinValue) ,
                    ExpiryDate = j.ExpiryDate.GetValueOrDefault(DateTime.MinValue) ,
                    JobDescriptionPDF = j.JobDescriptionPDF ?? "No PDF available"
                })
                .FirstOrDefault(m => m.Id == id);

            if ( job == null )
            {
                return NotFound();
            }

            return View(job);
        }

        // GET: Jobs/Create
        public IActionResult Create()
        {
            ViewData["BodyClass"] = "inner-page";
            return View();
        }

        // POST: Jobs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Id,Title,Description,CompanyName,Location,PostedDate,ExpiryDate,JobDescriptionPDF")] JobViewModel job)
        {
            ViewData["BodyClass"] = "inner-page";
            if ( ModelState.IsValid )
            {
                var newJob = new Job
                {
                    Title = job.Title ,
                    Description = job.Description ,
                    CompanyName = job.CompanyName ,
                    Location = job.Location ,
                    PostedDate = job.PostedDate ,
                    ExpiryDate = job.ExpiryDate ,
                    JobDescriptionPDF = job.JobDescriptionPDF
                };

                _context.Add(newJob);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(job);
        }

        // GET: Jobs/Edit/5
        public IActionResult Edit(int? id)
        {
            ViewData["BodyClass"] = "inner-page";
            if ( id == null )
            {
                return NotFound();
            }

            var job = _context.Jobs
                .Select(j => new JobViewModel
                {
                    Id = j.Id ,
                    Title = j.Title ,
                    Description = j.Description ,
                    CompanyName = j.CompanyName ,
                    Location = j.Location ,
                    PostedDate = j.PostedDate.GetValueOrDefault(DateTime.MinValue) ,
                    ExpiryDate = j.ExpiryDate.GetValueOrDefault(DateTime.MinValue) ,
                    JobDescriptionPDF = j.JobDescriptionPDF
                })
                .FirstOrDefault(j => j.Id == id);

            if ( job == null )
            {
                return NotFound();
            }
            return View(job);
        }

        // POST: Jobs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id , [Bind("Id,Title,Description,CompanyName,Location,PostedDate,ExpiryDate,JobDescriptionPDF")] JobViewModel job)
        {
            ViewData["BodyClass"] = "inner-page";
            if ( id != job.Id )
            {
                return NotFound();
            }

            if ( ModelState.IsValid )
            {
                try
                {
                    var updatedJob = new Job
                    {
                        Id = job.Id ,
                        Title = job.Title ,
                        Description = job.Description ,
                        CompanyName = job.CompanyName ,
                        Location = job.Location ,
                        PostedDate = job.PostedDate ,
                        ExpiryDate = job.ExpiryDate ,
                        JobDescriptionPDF = job.JobDescriptionPDF
                    };

                    _context.Update(updatedJob);
                    _context.SaveChanges();
                }
                catch ( DbUpdateConcurrencyException )
                {
                    if ( !JobExists(job.Id) )
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(job);
        }

        // GET: Jobs/Delete/5
        public IActionResult Delete(int? id)
        {
            ViewData["BodyClass"] = "inner-page";
            if ( id == null )
            {
                return NotFound();
            }

            var job = _context.Jobs
                .Select(j => new JobViewModel
                {
                    Id = j.Id ,
                    Title = j.Title ?? "N/A" ,
                    Description = j.Description ?? "N/A" ,
                    CompanyName = j.CompanyName ?? "N/A" ,
                    Location = j.Location ?? "N/A" ,
                    PostedDate = j.PostedDate.GetValueOrDefault(DateTime.MinValue) ,
                    ExpiryDate = j.ExpiryDate.GetValueOrDefault(DateTime.MinValue) ,
                    JobDescriptionPDF = j.JobDescriptionPDF ?? "No PDF available"
                })
                .FirstOrDefault(m => m.Id == id);

            if ( job == null )
            {
                return NotFound();
            }

            return View(job);
        }

        // POST: Jobs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var job = _context.Jobs.Find(id);
            _context.Jobs.Remove(job);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private bool JobExists(int id)
        {
            return _context.Jobs.Any(e => e.Id == id);
        }
    }
}
