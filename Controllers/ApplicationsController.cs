using Microsoft.AspNetCore.Mvc;
using JobPortal.Data;
using JobPortal.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace JobPortal.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Apply
        public IActionResult Apply(string jobTitle)
        {
            var model = new ApplicationViewModel { JobTitle = jobTitle };
            return View(model);
        }

        // POST: Apply
        [HttpPost]
        public async Task<IActionResult> Apply(ApplicationViewModel model)
        {
            if ( ModelState.IsValid )
            {
                // Save the uploaded files
                var uploads = Path.Combine(Directory.GetCurrentDirectory() , "wwwroot/uploads");
                if ( model.CV != null )
                {
                    var filePath = Path.Combine(uploads , model.CV.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.CV.CopyToAsync(stream);
                    }
                }

                if ( model.CoverLetter != null )
                {
                    var filePath = Path.Combine(uploads , model.CoverLetter.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.CoverLetter.CopyToAsync(stream);
                    }
                }

                if ( model.PassportOrID != null )
                {
                    var filePath = Path.Combine(uploads , model.PassportOrID.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.PassportOrID.CopyToAsync(stream);
                    }
                }

                if ( model.DegreeCertificates != null )
                {
                    var filePath = Path.Combine(uploads , model.DegreeCertificates.FileName);
                    using ( var stream = new FileStream(filePath , FileMode.Create) )
                    {
                        await model.DegreeCertificates.CopyToAsync(stream);
                    }
                }

                if ( model.AdditionalFiles != null && model.AdditionalFiles.Count > 0 )
                {
                    foreach ( var additionalFile in model.AdditionalFiles )
                    {
                        var filePath = Path.Combine(uploads , additionalFile.FileName);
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
    }
}
