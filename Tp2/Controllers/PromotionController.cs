using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Tp2.Models;
using Tp2.Models.Repositories;
using Tp2.ViewModels;

namespace Tp2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class PromotionController : Controller
    {
        private readonly IPromotionRepository _promotionRepository;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<PromotionController> _logger;

        public PromotionController(IPromotionRepository promotionRepository, IProductRepository productRepository, ILogger<PromotionController> logger)
        {
            _promotionRepository = promotionRepository;
            _productRepository = productRepository;
            _logger = logger;
        }

        // GET: Promotion
        public IActionResult Index()
        {
            var promotions = _promotionRepository.GetAll();

            // Récupérer les produits pour chaque promotion
            var promotionProducts = new Dictionary<int, List<string>>();
            foreach (var promotion in promotions)
            {
                var products = _promotionRepository.GetProductsInPromotion(promotion.PromotionId);
                promotionProducts[promotion.PromotionId] = products.Select(p => p.Name).ToList();
            }

            ViewBag.PromotionProducts = promotionProducts;
            return View(promotions);
        }

        // GET: Promotion/Details/5
        public IActionResult Details(int id)
        {
            var promotion = _promotionRepository.GetById(id);
            if (promotion == null)
            {
                return NotFound();
            }

            var products = _promotionRepository.GetProductsInPromotion(id);
            ViewBag.Products = products;

            return View(promotion);
        }

        // GET: Promotion/Create
        public IActionResult Create()
        {
            var viewModel = new PromotionViewModel
            {
                Promotion = new Promotion
                {
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(30)
                },
                AvailableProducts = _productRepository.GetAll()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PromotionViewModel viewModel)
        {
            // Créer une promotion simple sans validation
            var promotion = new Promotion
            {
                Name = viewModel.Promotion.Name,
                Description = viewModel.Promotion.Description,
                DiscountPercentage = viewModel.Promotion.DiscountPercentage,
                StartDate = viewModel.Promotion.StartDate,
                EndDate = viewModel.Promotion.EndDate,
                IsActive = viewModel.Promotion.IsActive
            };

            _promotionRepository.Add(promotion);

            // AJOUTER CETTE PARTIE POUR LES PRODUITS
            if (viewModel.SelectedProductIds != null && viewModel.SelectedProductIds.Any())
            {
                foreach (var productId in viewModel.SelectedProductIds)
                {
                    _promotionRepository.AddProductToPromotion(productId, promotion.PromotionId);
                }
            }

            // Rediriger directement
            TempData["Success"] = "Promotion créée avec succès !";
            return RedirectToAction(nameof(Index));
        }
        // GET: Promotion/Edit/5
        public IActionResult Edit(int id)
        {
            var promotion = _promotionRepository.GetById(id);
            if (promotion == null)
            {
                return NotFound();
            }

            var viewModel = new PromotionViewModel
            {
                Promotion = promotion,
                AvailableProducts = _productRepository.GetAll(),
                SelectedProductIds = promotion.ProductPromotions?.Select(pp => pp.ProductId).ToList() ?? new List<int>()
            };

            return View(viewModel);
        }
        // POST: Promotion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, PromotionViewModel viewModel)
        {
            if (id != viewModel.Promotion.PromotionId)
            {
                return NotFound();
            }

            // Version simplifiée - contourner la validation complexe
            try
            {
                // Valider seulement les dates
                if (viewModel.Promotion.EndDate <= viewModel.Promotion.StartDate)
                {
                    ModelState.AddModelError("", "La date de fin doit être après la date de début");
                    viewModel.AvailableProducts = _productRepository.GetAll();
                    return View(viewModel);
                }

                // Mettre à jour la promotion
                _promotionRepository.Update(viewModel.Promotion);

                // Gestion simplifiée des produits
                if (viewModel.SelectedProductIds != null)
                {
                    // Supprimer toutes les associations existantes
                    var existingAssociations = _promotionRepository.GetProductsInPromotion(id);
                    foreach (var product in existingAssociations)
                    {
                        _promotionRepository.RemoveProductFromPromotion(product.ProductId, id);
                    }

                    // Ajouter les nouvelles associations
                    foreach (var productId in viewModel.SelectedProductIds)
                    {
                        _promotionRepository.AddProductToPromotion(productId, id);
                    }
                }

                TempData["Success"] = "Promotion modifiée avec succès !";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la modification de la promotion");
                TempData["Error"] = "Une erreur est survenue lors de la modification";
                viewModel.AvailableProducts = _productRepository.GetAll();
                return View(viewModel);
            }
        }


        // GET: Promotion/Delete/5
        public IActionResult Delete(int id)
        {
            var promotion = _promotionRepository.GetById(id);
            if (promotion == null)
            {
                return NotFound();
            }

            var products = _promotionRepository.GetProductsInPromotion(id);
            ViewBag.Products = products;

            return View(promotion);
        }

        // POST: Promotion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _promotionRepository.Delete(id);
            TempData["Success"] = "Promotion supprimée avec succès !";
            return RedirectToAction(nameof(Index));
        }

        // Action pour activer/désactiver une promotion
        [HttpPost]
        public IActionResult ToggleActive(int id)
        {
            var promotion = _promotionRepository.GetById(id);
            if (promotion == null)
            {
                return NotFound();
            }

            promotion.IsActive = !promotion.IsActive;
            _promotionRepository.Update(promotion);

            return Json(new { success = true, isActive = promotion.IsActive });
        }
    }
}