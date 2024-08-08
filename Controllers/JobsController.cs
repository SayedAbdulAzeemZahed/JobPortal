using Microsoft.AspNetCore.Mvc;
using JobPortal.Data;
using JobPortal.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Threading.Tasks;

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
                    PostedDate = j.PostedDate ,
                    ExpiryDate = j.ExpiryDate ,
                    JobDescriptionPDFPath = j.JobDescriptionPDF ?? "N/A"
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
                    PostedDate = j.PostedDate ,
                    ExpiryDate = j.ExpiryDate ,
                    JobDescriptionPDFPath = j.JobDescriptionPDF ?? "N/A"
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
        public async Task<IActionResult> Create([Bind("Id,Title,Description,CompanyName,Location,PostedDate,ExpiryDate,JobDescriptionPDF")] JobViewModel job)
        {
            ViewData["BodyClass"] = "inner-page";
            if ( ModelState.IsValid )
            {
                string filePath = null;
                if ( job.JobDescriptionPDF != null )
                {
                    var fileName = Path.GetFileName(job.JobDescriptionPDF.FileName);
                    var uploadPath = Path.Combine(Directory.GetCurrentDirectory() , "wwwroot/uploads" , fileName);
                    filePath = Path.Combine("uploads" , fileName);
                    using ( var stream = new FileStream(uploadPath , FileMode.Create) )
                    {
                        await job.JobDescriptionPDF.CopyToAsync(stream);
                    }
                }

                var newJob = new Job
                {
                    Title = job.Title ,
                    Description = job.Description ,
                    CompanyName = job.CompanyName ,
                    Location = job.Location ,
                    PostedDate = job.PostedDate ,
                    ExpiryDate = job.ExpiryDate ,
                    JobDescriptionPDF = filePath
                };

                _context.Add(newJob);
                await _context.SaveChangesAsync();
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
                    PostedDate = j.PostedDate ,
                    ExpiryDate = j.ExpiryDate ,
                    JobDescriptionPDFPath = j.JobDescriptionPDF ?? "N/A"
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
        public async Task<IActionResult> Edit(int id , [Bind("Id,Title,Description,CompanyName,Location,PostedDate,ExpiryDate,JobDescriptionPDF")] JobViewModel job)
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
                    var updatedJob = await _context.Jobs.FindAsync(job.Id);
                    if ( updatedJob == null )
                    {
                        return NotFound();
                    }

                    updatedJob.Title = job.Title;
                    updatedJob.Description = job.Description;
                    updatedJob.CompanyName = job.CompanyName;
                    updatedJob.Location = job.Location;
                    updatedJob.PostedDate = job.PostedDate;
                    updatedJob.ExpiryDate = job.ExpiryDate;

                    if ( job.JobDescriptionPDF != null )
                    {
                        var fileName = Path.GetFileName(job.JobDescriptionPDF.FileName);
                        var uploadPath = Path.Combine(Directory.GetCurrentDirectory() , "wwwroot/uploads" , fileName);
                        var filePath = Path.Combine("uploads" , fileName);
                        using ( var stream = new FileStream(uploadPath , FileMode.Create) )
                        {
                            await job.JobDescriptionPDF.CopyToAsync(stream);
                        }
                        updatedJob.JobDescriptionPDF = filePath;
                    }

                    _context.Update(updatedJob);
                    await _context.SaveChangesAsync();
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
                .Select(j => new Job
                {
                    Id = j.Id ,
                    Title = j.Title ?? "N/A" ,
                    Description = j.Description ?? "N/A" ,
                    CompanyName = j.CompanyName ?? "N/A" ,
                    Location = j.Location ?? "N/A" ,
                    PostedDate = j.PostedDate ,
                    ExpiryDate = j.ExpiryDate ,
                    JobDescriptionPDF = j.JobDescriptionPDF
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
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if ( job != null )
            {
                _context.Jobs.Remove(job);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool JobExists(int id)
        {
            return _context.Jobs.Any(e => e.Id == id);
        }
    }

}
