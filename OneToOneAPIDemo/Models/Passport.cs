using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneAPIDemo.Models
{
    public class Passport
    {
        [Key, ForeignKey("Person")]   // Use PersonId as both PK & FK
        public int PersonId { get; set; }

        [Required]
        public string PassportNumber { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        // Navigation Property
        public Person? Person { get; set; }
    }
}
