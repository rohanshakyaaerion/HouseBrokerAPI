using HouseBrokerApplication.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace HouseBrokerApplication.Application.DTOs
{
    public class CreateListingDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public PropertyType PropertyType { get; set; }

        [Required]
        public string Location { get; set; }

        [Range(1000, double.MaxValue, ErrorMessage = "Price must be at least 1000.")]
        public decimal Price { get; set; }
    }
}
