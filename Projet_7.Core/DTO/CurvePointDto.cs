using System.ComponentModel.DataAnnotations;

namespace Projet_7.Core.DTO
{
    public class CurvePointDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Should not be empty.")]
        [Range(1, byte.MaxValue, ErrorMessage = "CurveId should be superior than 0.")]
        public byte CurveId { get; set; }

        public double? Term { get; set; }

        public double? CurvePointValue { get; set; }
    }
}
