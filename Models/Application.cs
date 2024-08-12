using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models
{
    public class Application
    {
        public int Id { get; set; }
        public string? JobTitle { get; set; }

        // Personal Information
        public string? FirstName { get; set; }
        public string? Surname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int GenderId { get; set; }
        public Gender? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }

        // Address
        public Address? CurrentAddress { get; set; }

        // Employment
        public int NationalityId { get; set; }
        public Country? Nationality { get; set; }
        public bool? CurrentlyEmployed { get; set; }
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
        public int HighestDegreeId { get; set; }
        public Degree? HighestDegree { get; set; }

        // Languages - Many-to-Many Relationship
        public List<ApplicationLanguage> ApplicationLanguages { get; set; } = new List<ApplicationLanguage>();

        // File Uploads
        public string? CVPath { get; set; }
        public string? CoverLetterPath { get; set; }
        public string? PassportOrIDPath { get; set; }
        public string? DegreeCertificatesPath { get; set; }
        public string? AdditionalFilesPath { get; set; }

        // Additional Information
        public string? HowDidYouHearAboutThisPosition { get; set; }
        public bool AppliedToOtherPositions { get; set; }
        public bool ConsiderForOtherPositions { get; set; }
        public bool ConfirmAccuracy { get; set; }
        public string? Captcha { get; set; }
    }


    public class Address
    {
        public string? Street { get; set; }
        public string? HouseNumber { get; set; }
        public string?  TownOrCity { get; set; }
        public int CountryId { get; set; }
        public Country? Country { get; set; }
        public string? PostalCode { get; set; }
    }

    public class ApplicationLanguage
    {
        public int ApplicationId { get; set; }
        public Application? Application { get; set; }

        public int LanguageId { get; set; }
        public Language? Language { get; set; }
    }
}
