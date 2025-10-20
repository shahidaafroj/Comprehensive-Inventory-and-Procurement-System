using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_R62_GA.Models
{
    [Table("Designation")]
    public class Designation
    {
        public int DesignationId { get; set; }

        [Required(ErrorMessage = "Designation Name is required")]
        [StringLength(100)]
        [Display(Name = "Designation")]
        public string? DesignationName { get; set; }

        [StringLength(250)]
        public string? Remarks { get; set; }
    }
}
