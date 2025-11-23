using Microsoft.AspNetCore.Mvc;
using Tp2.Models;
using Tp2.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace Tp2.Controllers
{
    public class WishlistController : Controller
    {
        private readonly AppDbContext _context;

        public WishlistController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Page de la wishlist
        public IActionResult Wishlist()
        {
            // 🔹 Récupérer la liste depuis la session
            var Wishlist = HttpContext.Session.GetObject<List<Product>>("Wishlist") ?? new List<Product>();
            return View(Wishlist);
        }

        // ✅ Ajouter un produit à la wishlist
        [HttpPost]
        public IActionResult Add(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return Json(new { success = false, message = "Produit introuvable" });

            var wishlist = HttpContext.Session.GetObject<List<Product>>("Wishlist") ?? new List<Product>();

            // 🔹 Vérifie si le produit est déjà dans la liste
            if (!wishlist.Any(p => p.ProductId == id))
            {
                wishlist.Add(product);
                HttpContext.Session.SetObject("Wishlist", wishlist);
            }

            return Json(new { success = true, message = "Produit ajouté à la wishlist" });
        }

        // ✅ Supprimer un produit de la wishlist
        [HttpPost]
        public IActionResult Remove(int id)
        {
            var wishlist = HttpContext.Session.GetObject<List<Product>>("Wishlist") ?? new List<Product>();

            var product = wishlist.FirstOrDefault(p => p.ProductId == id);
            if (product != null)
            {
                wishlist.Remove(product);
                HttpContext.Session.SetObject("Wishlist", wishlist);
            }

            return Json(new { success = true, message = "Produit supprimé de la wishlist" });
        }

        // ✅ Supprimer toute la wishlist (optionnel)
        [HttpPost]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("Wishlist");
            return Json(new { success = true, message = "Wishlist vidée" });
        }
    }
}
