using System;
using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversApp.Models
{
    public class DisasterIncident
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Incident Title")]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Location")]
        public string Location { get; set; }

        [Required]
        [Display(Name = "Date of Incident")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        // Optional: link to user who reported
        public string? ReporterId { get; set; }
    }
}
