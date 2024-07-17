using Microsoft.AspNetCore.Mvc;
using JobPortal.Data;
using JobPortal.Models;
using System.Linq;
using System.Threading.Tasks;
using System.IO;

namespace JobPortal.Controllers
{
    public class VacanciesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VacanciesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Action to display the list of vacancies
        public IActionResult Index()
        {
            var vacancies = _context.Jobs
                .Select(j => new JobViewModel
                {
                    Id = j.Id ,
                    Title = j.Title ?? "N/A" ,
                    Description = j.Description ?? "N/A" ,
                    CompanyName = j.CompanyName ?? "N/A" ,
                    Location = j.Location ?? "N/A" ,
                    PostedDate = j.PostedDate ,
                    ExpiryDate = j.ExpiryDate ,
                    JobDescriptionPDFPath = j.JobDescriptionPDF
                })
                .ToList();

            return View(vacancies);
        }

        // Action to display the details of a job
        public IActionResult Details(int? id)
        {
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

        // Action to display the application form
        public IActionResult Apply(string jobTitle)
        {
            var model = new ApplicationViewModel { JobTitle = jobTitle };
            return View(model);
        }

        // Action to handle the form submission
        [HttpPost]
        public async Task<IActionResult> Apply(ApplicationViewModel model)
        {
            if ( ModelState.IsValid )
            {
                // Save the uploaded files
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory() , "wwwroot/uploads");

                if ( !Directory.Exists(uploadPath) )
                {
                    Directory.CreateDirectory(uploadPath);
                }

                if ( model.CV != null )
                {
                    var filePath = Path.Combine(uploadPath , model.CV.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.CV.CopyToAsync(stream);
                    }
                }

                if ( model.CoverLetter != null )
                {
                    var filePath = Path.Combine(uploadPath , model.CoverLetter.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.CoverLetter.CopyToAsync(stream);
                    }
                }

                if ( model.PassportOrID != null )
                {
                    var filePath = Path.Combine(uploadPath , model.PassportOrID.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.PassportOrID.CopyToAsync(stream);
                    }
                }

                if ( model.DegreeCertificates != null )
                {
                    var filePath = Path.Combine(uploadPath , model.DegreeCertificates.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.DegreeCertificates.CopyToAsync(stream);
                    }
                }

                if ( model.AdditionalFiles != null && model.AdditionalFiles.Count > 0 )
                {
                    foreach ( var additionalFile in model.AdditionalFiles )
                    {
                        var filePath = Path.Combine(uploadPath , additionalFile.FileName);
                        using ( var stream = new FileStream(filePath , FileMode.Create) )
                        {
                            await additionalFile.CopyToAsync(stream);
                        }
                    }
                }

                // Save the application data to the database
                // Implement your data saving logic here
                // For example:
                // _context.Applications.Add(new Application { ... });
                // await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            return View(model);
        }
    }
}
