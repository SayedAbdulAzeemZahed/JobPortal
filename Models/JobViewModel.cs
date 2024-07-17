using System;
using Microsoft.AspNetCore.Http;

namespace JobPortal.Models
{
    public class JobViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? CompanyName { get; set; }
        public string? Location { get; set; }
        public DateTime PostedDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public IFormFile JobDescriptionPDF { get; set; }
        public string? JobDescriptionPDFPath { get; set; } // Add this to store the file path
    }
}
