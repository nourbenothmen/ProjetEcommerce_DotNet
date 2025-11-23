using System.ComponentModel.DataAnnotations;

namespace Tp2.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(1000)]
        public string Comment { get; set; }

        [StringLength(100)]
        public string ReviewerName { get; set; } = "Anonyme";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual Product? Product { get; set; }
    }
}
