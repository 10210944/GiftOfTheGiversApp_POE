using System;
using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversApp.Models
{
    public class Donation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Donor Name")]
        public string DonorName { get; set; }

        [Required]
        [Display(Name = "Resource Type")]
        public string ResourceType { get; set; } // e.g., Food, Clothing, Medical

        [Required]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; }

        [Display(Name = "Donation Date")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;

        // Optional: link to user who made the donation
        public string? UserId { get; set; }
    }
}
