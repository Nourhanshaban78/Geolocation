using System.ComponentModel.DataAnnotations;

namespace Assignment.DTOs
{
    public class TemporalBlockRequest
    {
        [Required]
        [StringLength(2, MinimumLength = 2)]
        public string CountryCode { get; set; } = string.Empty;

        [Required]
        [Range(1, 1440, ErrorMessage = "durationMinutes must be between 1 and 1440.")]
        public int DurationMinutes { get; set; }
    }
}
