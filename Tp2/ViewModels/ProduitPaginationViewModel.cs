using Tp2.Models;

namespace Tp2.ViewModels
{
    public class ProduitPaginationViewModel
    {

        public List<Product> Products { get; set; }
        public int PageActuelle { get; set; }
        public int TotalPages { get; set; }

    }
}
