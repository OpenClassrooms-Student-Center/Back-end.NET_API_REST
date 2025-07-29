using System.ComponentModel.DataAnnotations;

namespace Projet_7.Core.DTO
{
    public class BidDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Account is required.")]
        public string Account { get; set; } = string.Empty;
        [Required(ErrorMessage = "Bid type is required.")]
        public string BidType { get; set; } = string.Empty;
        [Range(0, double.MaxValue, ErrorMessage = "Bid quantity cannot be negative.")]
        public double? BidQuantity { get; set; }
    }
}

