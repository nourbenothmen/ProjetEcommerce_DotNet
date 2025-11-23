using System.ComponentModel.DataAnnotations;

namespace Tp2.Models
{
    public class Promotion
    {
        [Key]
        public int PromotionId { get; set; }

        [Required(ErrorMessage = "Le nom de la promotion est requis")]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Le pourcentage de réduction est requis")]
        [Range(1, 100, ErrorMessage = "Le pourcentage doit être entre 1 et 100")]
        public int DiscountPercentage { get; set; }   // ⬅ CHANGÉ EN int

        [Required(ErrorMessage = "La date de début est requise")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "La date de fin est requise")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<ProductPromotion>? ProductPromotions { get; set; }
    }
}
