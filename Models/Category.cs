using System.ComponentModel.DataAnnotations;

namespace FinalProject_R62_GA.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Category with this name already exists.")]
        public string? CategoryName { get; set; }
        public ICollection<SubCategory>? SubCategories { get; set; }
    }
}
