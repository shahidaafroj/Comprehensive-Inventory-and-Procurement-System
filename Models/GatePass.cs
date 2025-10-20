using FinalProject_R62_GA.Attributes;
using System.ComponentModel.DataAnnotations;

namespace FinalProject_R62_GA.Models
{


    public class GatePass
    {
        public int GatePassId { get; set; }

        [Required(ErrorMessage = "Gate Pass Number is required")]
        [Display(Name = "Gate Pass No")]
        public string GatePassNumber { get; set; }  //GP-20250506-001

        [Display(Name = "Type")]
        public GatePassType Type { get; set; } // Incoming/Outgoing

        [DataType(DataType.Date)]
        [Display(Name = "Issue Date")]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        [Display(Name = "Valid Until")]
        public DateTime? ValidUntilDate { get; set; }

        // Relationship: Which Purchase Order is this linked to?
        public int? PurchaseOrderId { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }

        // Relationship: Supplier (if applicable)
        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }


        [Display(Name = "Vehicle No")]
        public string VehicleNo { get; set; }

        [Display(Name = "Driver Name")]
        public string DriverName { get; set; }

        // Relationship: Issued by which Employee?
        [Display(Name = "Issued By")]
        public int IssuedByEmployeeId { get; set; }
        public Employee? IssuedByEmployee { get; set; }

        // Relationship: Approved by (optional)
        [Display(Name = "Approved By")]
        public int? ApprovedByEmployeeId { get; set; }
        public Employee? ApprovedByEmployee { get; set; }

        [Display(Name = "Status")]
        public GatePassStatus Status { get; set; } = GatePassStatus.Pending;

        [StringLength(500)]
        [NoHtmlOrLinks] // Use your existing custom attribute
        public string? Remarks { get; set; }

        // Relationship: Warehouse (if location-specific)
        public int? WarehouseId { get; set; }
        public Warehouse? Warehouse { get; set; }

        // Navigation to Items
        public ICollection<GatePassItem>? GatePassItems { get; set; }
    }

    public enum GatePassType { Incoming, Outgoing }
    public enum GatePassStatus { Pending, Approved, Rejected, Completed }
}


