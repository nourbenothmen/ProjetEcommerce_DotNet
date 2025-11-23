using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Tp2.ViewModels
{
    public class OrderViewModel
    {
        [Required(ErrorMessage = "L'adresse de livraison est obligatoire.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Le mode de paiement est obligatoire.")]
        public string PaymentMethod { get; set; }

        public decimal TotalAmount { get; set; }
        public List<CartItemViewModel> CartItems { get; set; }
    }
}
