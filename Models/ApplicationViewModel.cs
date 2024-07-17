using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models
{
    public class ApplicationViewModel
    {
        public string? JobTitle { get; set; }

        // Personal Information
        [Required]
        public string? FirstName { get; set; }
        [Required]
        public string? Surname { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required]
        public string? Gender { get; set; }
        [Required]
        public string? PhoneNumber { get; set; }
        [Required]
        [EmailAddress]
        public string? EmailAddress { get; set; }
        [Required]
        [EmailAddress]
        [Compare("EmailAddress" , ErrorMessage = "Email and Confirmation Email must match.")]
        public string? ReTypeEmailAddress { get; set; }

        // Address
        public AddressViewModel CurrentAddress { get; set; } = new AddressViewModel();

        // Employment
        public string? Nationality { get; set; }
        public bool CurrentlyEmployed { get; set; }
        public string? StudyStation { get; set; }
        public bool CurrentlyIntern { get; set; }
        public string? InternDutyStation { get; set; }
        public bool PreviouslyEmployed { get; set; }
        public bool RelativesEmployed { get; set; }
        public string? RelationshipWithRelative { get; set; }
        public bool DrivingLicense { get; set; }
        public DateTime EarliestStartDate { get; set; }
        public string? NoticePeriod { get; set; }
        public string? ShiftWork { get; set; }

        // Work Experience and Education
        public string? YearsOfExperience { get; set; }
        public string? SpecificExperience { get; set; }
        public string? HighestDegree { get; set; }
        public string? Languages { get; set; }

        // File Uploads
        public IFormFile? CV { get; set; }
        public IFormFile? CoverLetter { get; set; }
        public IFormFile? PassportOrID { get; set; }
        public IFormFile? DegreeCertificates { get; set; }
        public List<IFormFile>? AdditionalFiles { get; set; }

        // Additional Information
        public string? HowDidYouHearAboutThisPosition { get; set; }
        public bool AppliedToOtherPositions { get; set; }
        public bool ConsiderForOtherPositions { get; set; }
        public bool ConfirmAccuracy { get; set; }
        public string? Captcha { get; set; }
    }

    public class AddressViewModel
    {
        [Required]
        public string? Street { get; set; }
        [Required]
        public string? HouseNumber { get; set; }
        [Required]
        public string? TownOrCity { get; set; }
        [Required]
        public string? Country { get; set; }
        [Required]
        public string? PostalCode { get; set; }
    }
}
