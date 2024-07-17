using Microsoft.AspNetCore.Mvc;
using JobPortal.Data;
using JobPortal.Models;
using System.Linq;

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
                    PostedDate = j.PostedDate.GetValueOrDefault(DateTime.MinValue) ,
                    ExpiryDate = j.ExpiryDate.GetValueOrDefault(DateTime.MinValue) ,
                    JobDescriptionPDF = j.JobDescriptionPDF ?? "No PDF available"
                })
                .ToList();

            return View(vacancies);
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
                if ( model.CV != null )
                {
                    var filePath = Path.Combine("wwwroot/uploads" , model.CV.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.CV.CopyToAsync(stream);
                    }
                }

                if ( model.CoverLetter != null )
                {
                    var filePath = Path.Combine("wwwroot/uploads" , model.CoverLetter.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.CoverLetter.CopyToAsync(stream);
                    }
                }

                if ( model.PassportOrID != null )
                {
                    var filePath = Path.Combine("wwwroot/uploads" , model.PassportOrID.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.PassportOrID.CopyToAsync(stream);
                    }
                }

                if ( model.DegreeCertificates != null )
                {
                    var filePath = Path.Combine("wwwroot/uploads" , model.DegreeCertificates.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.DegreeCertificates.CopyToAsync(stream);
                    }
                }

                if ( model.AdditionalFiles != null && model.AdditionalFiles.Count > 0 )
                {
                    foreach ( var additionalFile in model.AdditionalFiles )
                    {
                        var filePath = Path.Combine("wwwroot/uploads" , additionalFile.FileName);
                        using ( var stream = new FileStream(filePath , FileMode.Create) )
                        {
                            await additionalFile.CopyToAsync(stream);
                        }
                    }
                }

                // Save the application data to the database (implement your data saving logic here)
                // For example:
                // _context.Applications.Add(new Application
                // {
                //     // map properties from model to the Application entity
                // });
                // await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            return View(model);
        }

        // Action to display the details of a specific vacancy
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

    }
}
