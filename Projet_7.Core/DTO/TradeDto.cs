using System.ComponentModel.DataAnnotations;

namespace Projet_7.Core.DTO
{
    public class TradeDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Account is required.")]
        public string Account { get; set; } = string.Empty;
        [Required(ErrorMessage = "Deal type is required.")]
        public string DealType { get; set; } = string.Empty;
        [Range(0, double.MaxValue, ErrorMessage = "Buy quantity cannot be negative.")]
        public double? BuyQuantity { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Sell quantity cannot be negative.")]
        public double? SellQuantity { get; set; }
    }

}
