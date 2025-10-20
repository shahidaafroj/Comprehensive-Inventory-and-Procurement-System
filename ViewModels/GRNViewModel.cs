using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FinalProject_R62_GA.Models
{
    public class GRNViewModel
    {
        public int GRNId { get; set; }
        public string? GRNNumber { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [Required]
        public int PurchaseOrderId { get; set; }

        public int? WarehouseId { get; set; }

        [Required]
        public DateTime ReceivedDate { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public string? InvoiceNo { get; set; }

        public string? ReceivedBy { get; set; }

        public List<GRNItemViewModel> GRNItems { get; set; } = new();
    }
}
