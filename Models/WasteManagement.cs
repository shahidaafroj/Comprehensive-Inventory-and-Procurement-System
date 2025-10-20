using System.ComponentModel.DataAnnotations;

namespace FinalProject_R62_GA.Models
{
    public class WasteManagement
    {
        public int WasteManagementId { get; set; }

        public int StockId { get; set; }
        public Stock? Stock { get; set; }

        [Required(ErrorMessage = "Give quantity of spoiled product")]
        [Range(1, double.MaxValue, ErrorMessage = "The amount wasted must be greater than 1.")]
        public decimal DamagedQuantity { get; set; }

        [Required(ErrorMessage = "Leave the reason")]
        public string Reason { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select date")]
        public DateTime WasteDate { get; set; } = DateTime.Now;

        public string? HandledBy { get; set; }
    }
}
