using System.ComponentModel.DataAnnotations;

namespace FinalProject_R62_GA.Models
{
    public class GRNItemViewModel
    {
        [Required]
        public int ItemId { get; set; }

        public string? ItemName { get; set; }
        public int UnitId { get; set; }

        [Required]
        public decimal Quantity { get; set; }

        [Required]
        public decimal QuantityReceived { get; set; }

        public decimal? RemainingQuantity { get; set; }

        public string? NameOfUnit { get; set; }

        public int? LocationComponentId { get; set; }

        public bool? Inspection { get; set; }
    }
}
