using Microsoft.AspNetCore.Mvc;
using JobPortal.Data;
using JobPortal.Models;
using System.IO;
using System.Threading.Tasks;

namespace JobPortal.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Applications/Apply/5
        public IActionResult Apply(int id)
        {
            var job = _context.Jobs.Find(id);
            if ( job == null )
            {
                return NotFound();
            }

            var applicationViewModel = new ApplicationViewModel
            {
                JobTitle = job.Title
            };

            return View(applicationViewModel);
        }

        // POST: Applications/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(ApplicationViewModel model)
        {
            if ( ModelState.IsValid )
            {
                var application = new Application
                {
                    JobTitle = model.JobTitle ,
                    // Personal Information
                    FirstName = model.FirstName ,
                    Surname = model.Surname ,
                    DateOfBirth = model.DateOfBirth ,
                    Gender = model.Gender ,
                    PhoneNumber = model.PhoneNumber ,
                    EmailAddress = model.EmailAddress ,
                    ReTypeEmailAddress = model.ReTypeEmailAddress ,
                    // Address
                    Street = model.CurrentAddress.Street ,
                    HouseNumber = model.CurrentAddress.HouseNumber ,
                    TownOrCity = model.CurrentAddress.TownOrCity ,
                    Country = model.CurrentAddress.Country ,
                    PostalCode = model.CurrentAddress.PostalCode ,
                    // Employment
                    Nationality = model.Nationality ,
                    CurrentlyEmployed = model.CurrentlyEmployed ,
                    StudyStation = model.StudyStation ,
                    CurrentlyIntern = model.CurrentlyIntern ,
                    InternDutyStation = model.InternDutyStation ,
                    PreviouslyEmployed = model.PreviouslyEmployed ,
                    RelativesEmployed = model.RelativesEmployed ,
                    RelationshipWithRelative = model.RelationshipWithRelative ,
                    DrivingLicense = model.DrivingLicense ,
                    EarliestStartDate = model.EarliestStartDate ,
                    NoticePeriod = model.NoticePeriod ,
                    ShiftWork = model.ShiftWork ,
                    // Work Experience and Education
                    YearsOfExperience = model.YearsOfExperience ,
                    SpecificExperience = model.SpecificExperience ,
                    HighestDegree = model.HighestDegree ,
                    Languages = model.Languages ,
                    // File Uploads
                    CVPath = await SaveFile(model.CV) ,
                    CoverLetterPath = await SaveFile(model.CoverLetter) ,
                    PassportOrIDPath = await SaveFile(model.PassportOrID) ,
                    DegreeCertificatesPath = await SaveFile(model.DegreeCertificates) ,
                    AdditionalFilesPath = string.Join(";" , await SaveFiles(model.AdditionalFiles)) ,
                    // Additional Information
                    HowDidYouHearAboutThisPosition = model.HowDidYouHearAboutThisPosition ,
                    AppliedToOtherPositions = model.AppliedToOtherPositions ,
                    ConsiderForOtherPositions = model.ConsiderForOtherPositions ,
                    ConfirmAccuracy = model.ConfirmAccuracy ,
                    Captcha = model.Captcha
                };

                _context.Applications.Add(application);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index" , "Vacancies");
            }
            return View(model);
        }

        private async Task<string> SaveFile(IFormFile file)
        {
            if ( file == null ) return null;

            var filePath = Path.Combine("wwwroot/uploads" , file.FileName);
            using ( var stream = new FileStream(filePath , FileMode.Create) )
            {
                await file.CopyToAsync(stream);
            }
            return filePath;
        }

        private async Task<List<string>> SaveFiles(List<IFormFile> files)
        {
            var filePaths = new List<string>();
            if ( files != null )
            {
                foreach ( var file in files )
                {
                    var filePath = await SaveFile(file);
                    filePaths.Add(filePath);
                }
            }
            return filePaths;
        }
    }
}
