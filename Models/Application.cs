using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models
{
    public class Application
    {
        public int Id { get; set; }
        public string JobTitle { get; set; }

        // Personal Information
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string ReTypeEmailAddress { get; set; }

        // Address
        public string Street { get; set; }
        public string HouseNumber { get; set; }
        public string TownOrCity { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }

        // Employment
        public string Nationality { get; set; }
        public bool CurrentlyEmployed { get; set; }
        public string StudyStation { get; set; }
        public bool CurrentlyIntern { get; set; }
        public string InternDutyStation { get; set; }
        public bool PreviouslyEmployed { get; set; }
        public bool RelativesEmployed { get; set; }
        public string RelationshipWithRelative { get; set; }
        public bool DrivingLicense { get; set; }
        public DateTime EarliestStartDate { get; set; }
        public string NoticePeriod { get; set; }
        public string ShiftWork { get; set; }

        // Work Experience and Education
        public string YearsOfExperience { get; set; }
        public string SpecificExperience { get; set; }
        public string HighestDegree { get; set; }
        public string Languages { get; set; }

        // File Uploads
        public string CVPath { get; set; }
        public string CoverLetterPath { get; set; }
        public string PassportOrIDPath { get; set; }
        public string DegreeCertificatesPath { get; set; }
        public string AdditionalFilesPath { get; set; }

        // Additional Information
        public string HowDidYouHearAboutThisPosition { get; set; }
        public bool AppliedToOtherPositions { get; set; }
        public bool ConsiderForOtherPositions { get; set; }
        public bool ConfirmAccuracy { get; set; }
        public string Captcha { get; set; }
    }
}
