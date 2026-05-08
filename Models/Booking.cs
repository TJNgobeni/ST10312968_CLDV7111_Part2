using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace EventEase.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        [Required(ErrorMessage = "Booking reference is required.")]
        [StringLength(50)]
        [Display(Name = "Booking Reference")]
        public string BookingReference { get; set; } = string.Empty;
        [Required(ErrorMessage = "Venue is required.")]
        [Display(Name = "Venue")]
        public int VenueId { get; set; }
        [Required(ErrorMessage = "Event is required.")]
        [Display(Name = "Event")]
        public int EventId { get; set; }
        [Required(ErrorMessage = "Start date is required.")]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "End date is required.")]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        [StringLength(500)]
        public string? Notes { get; set; }
        [Display(Name = "Created On")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        // ADD THESE:
        public string? ImageUrl { get; set; }
        public string? DocumentName { get; set; }

        [NotMapped]
        public IFormFile? imageFile { get; set; }

        [NotMapped]
        public IFormFile? documentFile { get; set; }

        // Navigation properties
        public Venue? Venue { get; set; }
        public Event? Event { get; set; }
    }
}