using System;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models
{
    public class Message
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(200)]
        public string Subject { get; set; }

        [Required]
        public string MessageContent { get; set; }

        public DateTime DateSent { get; set; } = DateTime.Now;
    }
}
