using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models
{
    public class ViewModel
    {
        public string? FirstName { get; set; }
        public string? Surname { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? RetypeEmailAddress { get; set; }
        public string? Street { get; set; }
        public string? HouseNumber { get; set; }
        public string? PostalCode { get; set; }
        public string? TownOrCity { get; set; }
        public string? Country { get; set; }
        public string? Nationality { get; set; }
        public string? RelationshipToCurrentEmployee { get; set; }
        public string? NoticePeriod { get; set; }
        public string? SpecificExperience { get; set; }
        public string? HighestDegree { get; set; }
        public string? Languages { get; set; }
        public IFormFile? CV { get; set; }
        public IFormFile? CoverLetter { get; set; }
        public IFormFile? PassportOrID { get; set; }
        public IFormFile? Degree { get; set; }
        public List<IFormFile>? AdditionalFiles { get; set; }
        public string? HowDidYouHear { get; set; }
    }
}
