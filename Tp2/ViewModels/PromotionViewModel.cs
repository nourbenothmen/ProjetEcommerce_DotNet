using Tp2.Models;

namespace Tp2.ViewModels
{
    public class PromotionViewModel
    {
        public Promotion Promotion { get; set; }
        public List<int> SelectedProductIds { get; set; } = new List<int>();
        public IEnumerable<Product> AvailableProducts { get; set; }
    }
}