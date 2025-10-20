using System.ComponentModel.DataAnnotations;

namespace FinalProject_R62_GA.Models
{
    public class PurchaseRequisition
    {
        public int PurchaseRequisitionId { get; set; }
       
        [Display(Name = "Requisition Number")]
        [StringLength(50)]
        public string? PurchaseRequisitionNumber { get; set; } //Auto-generated PurchaseRequisitionNumber: PR-20250506-0001
 
        [DataType(DataType.Date)]
        [Display(Name = "Requisition Date")]
        public DateTime Date { get; set; }

        public int RequisitionId { get; set; }
        public string? RequisitionNumber { get; set; } // Auto-generated RequisitionNumber: REQ-20250506-0001
        public Requisition? Requisition { get; set; }

        public ICollection<PurchaseRequisitionItem>? PurchaseRequisitionItems { get; set; } = new List<PurchaseRequisitionItem>();

        [StringLength(250)]
        public string? Remarks { get; set; }
    }
}
