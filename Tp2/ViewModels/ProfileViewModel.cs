using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Tp2.Models;

namespace Tp2.ViewModels
{
    public class ProfileViewModel
    {
        // Informations utilisateur
        [Display(Name = "Nom d'utilisateur")]
        public string UserName { get; set; }

        [Display(Name = "Email")]
        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Adresse")]
        public string Address { get; set; }

        [Display(Name = "Téléphone")]
        public string PhoneNumber { get; set; }

        // Pour le changement de mot de passe
        [DataType(DataType.Password)]
        [Display(Name = "Ancien mot de passe")]
        public string OldPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Nouveau mot de passe")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Les mots de passe ne correspondent pas.")]
        [Display(Name = "Confirmer le nouveau mot de passe")]
        public string ConfirmPassword { get; set; }

        // Commandes de l'utilisateur
        public List<Order> Orders { get; set; }
    }
}
