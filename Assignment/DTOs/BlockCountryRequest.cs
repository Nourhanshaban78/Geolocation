using System.ComponentModel.DataAnnotations;

namespace Assignment.DTOs
{
    public class BlockCountryRequest
    {
        [Required]
        [StringLength(2, MinimumLength = 2)]
        public string CountryCode { get; set; } = string.Empty;
    }
}
