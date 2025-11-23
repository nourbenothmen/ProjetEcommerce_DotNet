using System.ComponentModel.DataAnnotations;

namespace Tp2.Models
{
    public class ProductPromotion
    {
        [Key]
        public int ProductPromotionId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int PromotionId { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual Product? Product { get; set; }
        public virtual Promotion? Promotion { get; set; }
    }
}