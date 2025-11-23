using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tp2.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        [Display(Name = "Nom")]
        public string CategoryName { get; set; }

        // 🔹 Pour indiquer si cette catégorie a un parent (donc c’est une sous-catégorie)
        public int? ParentCategoryId { get; set; }

        // 🔹 Navigation vers le parent
        public Category ParentCategory { get; set; }

        // 🔹 Navigation vers les enfants (sous-catégories)
        public ICollection<Category> SubCategories { get; set; } = new List<Category>();

        // 🔹 Relation avec les produits
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
