using Microsoft.AspNetCore.Mvc;
using JobPortal.Data;
using JobPortal.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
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
        public async Task<IActionResult> Apply(string jobTitle)
        {
            // Load the lookup data
            var genders = await _context.Genders.ToListAsync();
            var countries = await _context.Countries.ToListAsync();
            var degrees = await _context.Degrees.ToListAsync();
            var languages = await _context.Languages.ToListAsync();

            var model = new ApplicationViewModel
            {
                JobTitle = jobTitle ,
                Genders = genders ,
                Countries = countries ,
                Degrees = degrees ,
                Languages = languages
            };

            return View(model);
        }

        // Action to handle the form submission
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

                // Save the application data to the database
                var application = new Application
                {
                    JobTitle = model.JobTitle ,
                    FirstName = model.FirstName ,
                    Surname = model.Surname ,
                    DateOfBirth = model.DateOfBirth ,
                    GenderId = model.GenderId ,
                    PhoneNumber = model.PhoneNumber ,
                    EmailAddress = model.EmailAddress ,
                    CurrentAddress = new Address
                    {
                        Street = model.CurrentAddress.Street ,
                        HouseNumber = model.CurrentAddress.HouseNumber ,
                        TownOrCity = model.CurrentAddress.TownOrCity ,
                        CountryId = model.CurrentAddress.CountryId ,
                        PostalCode = model.CurrentAddress.PostalCode
                    } ,
                    NationalityId = model.NationalityId ,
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
                    YearsOfExperience = model.YearsOfExperience ,
                    SpecificExperience = model.SpecificExperience ,
                    HighestDegreeId = model.HighestDegreeId ,
                    ApplicationLanguages = model.LanguagesIds?.Select(id => new ApplicationLanguage
                    {
                        LanguageId = id
                    }).ToList() ?? new List<ApplicationLanguage>() ,
                    HowDidYouHearAboutThisPosition = model.HowDidYouHearAboutThisPosition ,
                    AppliedToOtherPositions = model.AppliedToOtherPositions ,
                    ConsiderForOtherPositions = model.ConsiderForOtherPositions ,
                    ConfirmAccuracy = model.ConfirmAccuracy ,
                    Captcha = model.Captcha ,
                    CVPath = model.CV?.FileName ,
                    CoverLetterPath = model.CoverLetter?.FileName ,
                    PassportOrIDPath = model.PassportOrID?.FileName ,
                    DegreeCertificatesPath = model.DegreeCertificates?.FileName ,
                    AdditionalFilesPath = model.AdditionalFiles != null && model.AdditionalFiles.Any()
                        ? string.Join("," , model.AdditionalFiles.Select(f => f.FileName))
                        : null
                };

                _context.Applications.Add(application);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index" , "Home");
            }

            // Reload the dropdown data if validation fails
            model.Genders = await _context.Genders.ToListAsync();
            model.Countries = await _context.Countries.ToListAsync();
            model.Degrees = await _context.Degrees.ToListAsync();
            model.Languages = await _context.Languages.ToListAsync();

            return View(model);
        }
    }
}
