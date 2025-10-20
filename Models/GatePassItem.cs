using System.ComponentModel.DataAnnotations;

namespace FinalProject_R62_GA.Models
{
    public class GatePassItem
    {
        public int GatePassItemId { get; set; }

        [Required]
        public int ItemId { get; set; }
        public Item? Item { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public int GatePassId { get; set; }
        public GatePass? GatePass { get; set; }
    }
}
