using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tp2.Models;
using Tp2.Models;
using Tp2.Models.Repositories;
using Tp2.Models.Repositories;
using Tp2.ViewModels;

namespace Tp2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class ProductController : Controller
    {
        private readonly IProductRepository ProductRepository;
        private readonly ICategorieRepository CategRepository;
        private readonly IWebHostEnvironment hostingEnvironment;
        public ProductController(IProductRepository prodRepository, ICategorieRepository categRepository,
       IWebHostEnvironment hostingEnvironment)
        {
            ProductRepository = prodRepository;
            CategRepository = categRepository;
            this.hostingEnvironment = hostingEnvironment;
        }

        // GET: ProductController
        // Show all products
        [AllowAnonymous]


        public IActionResult Index(int? categoryId, decimal? minPrice, decimal? maxPrice, int page = 1)
        {
            int pageSize = 4;

            // Charger les catégories principales avec leurs sous-catégories
            var categories = CategRepository.GetAll() // ou mieux utiliser une méthode GetMainCategoriesWithSub
                .Where(c => c.ParentCategoryId == null)
                .ToList();
            ViewData["Categories"] = categories;


            // Requête de base
            IQueryable<Product> productsQuery = ProductRepository.GetAllProducts();

            // 🟢 Filtrage par catégorie
            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            // 🟢 Filtrage par prix
            if (minPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price <= maxPrice.Value);
            }

            // Pagination
            var totalProducts = productsQuery.Count();
            var products = productsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            ViewBag.CurrentPage = page;

            // 🟡 Pour garder les valeurs dans la vue
            ViewBag.CategoryId = categoryId;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View(products);
        }

        /*
        public IActionResult Index(int? categoryId)
        {
            // Charger les catégories pour le filtre ou l’affichage
            var categories = CategRepository.GetAll();
            ViewData["Categories"] = categories;

            // Charger tous les produits
            var products = ProductRepository.GetAll();

            // Si une catégorie est sélectionnée, filtrer les produits
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
            }

            // Passer la catégorie sélectionnée à la vue (utile pour garder le filtre actif)
            ViewBag.CategoryId = categoryId;

            // Afficher les produits dans la vue
            return View(products);
        }*/



        [AllowAnonymous]
        // GET: ProductController/Details/5
        // Show details of a specific product
        public ActionResult Details(int id)
        {
            var product = ProductRepository.GetById(id);  // ✅ use GetById
            if (product == null)
                return NotFound();

            return View(product);
        }

        // GET: ProductController/Create
        // Display the create product form

        // GET: ProductController/Create
        public ActionResult Create()
        {
            var categories = CategRepository.GetAll()
                .Where(c => c.ParentCategoryId == null)
                //.Include(c => c.SubCategories) // ❌ Provoque CS1061
                .ToList();

            // Correction : Chargez d'abord les catégories principales, puis chargez leurs sous-catégories manuellement
            foreach (var category in categories)
            {
                category.SubCategories = CategRepository.GetAll()
                    .Where(sub => sub.ParentCategoryId == category.CategoryId)
                    .ToList();
            }

            ViewData["Categories"] = categories;

            return View();
        }
        [HttpGet]
        public JsonResult GetSubCategories(int categoryId)
        {
            try
            {
                // Récupérer les sous-catégories de la catégorie parent
                var subCategories = CategRepository.GetAll()
                    .Where(c => c.ParentCategoryId == categoryId)
                    .Select(c => new
                    {
                        categoryId = c.CategoryId,
                        categoryName = c.CategoryName
                    })
                    .ToList();

                return Json(subCategories);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur: {ex.Message}");
                return Json(new List<object>());
            }
        }



        // POST: ProductController/Create
        // Handle the form submission for creating a new product
        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                string uniqueFileName = null;

                // Check if user selected an image
                if (model.ImagePath != null)
                {
                    // Path to wwwroot/images folder
                    string uploadsFolder = Path.Combine(hostingEnvironment.WebRootPath, "images");

                    // Make sure file name is unique
                    uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagePath.FileName;

                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Copy file to wwwroot/images
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        model.ImagePath.CopyTo(fileStream);
                    }
                }

                // Create new Product object
                Product newProduct = new Product
                {
                    Name = model.Name,
                    Price = model.Price,
                    QteStock = model.QteStock,
                    CategoryId = model.CategoryId,
                    Image = uniqueFileName,  // Save file name to database
                    //Category = model.Category // Initialisation obligatoire
                };

                // Add product to repository
                ProductRepository.Add(newProduct);

                // Redirect to details page of the new product
                return RedirectToAction("Details", new { id = newProduct.ProductId });
            }

            // If validation fails, reload categories for dropdown
            ViewBag.CategoryId = new SelectList(
                CategRepository.GetAll(),
                "CategoryId",
                "CategoryName",
                model.CategoryId);

            return View(model);
        }

        // GET: ProductController/Edit/5
        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            // Charger les catégories
            var categories = CategRepository.GetAll();
            ViewData["Categories"] = categories;

            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "CategoryName");
            Product product = ProductRepository.GetById(id);

            if (product == null)
                return NotFound();

            var productEditViewModel = new EditViewModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                QteStock = product.QteStock,
                CategoryId = product.CategoryId,
                ExistingImagePath = product.Image ?? string.Empty,
                ImagePath = null!
            };

            return View(productEditViewModel);
        }


        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EditViewModel model)
        {
            ViewBag.CategoryId = new SelectList(CategRepository.GetAll(), "CategoryId", "CategoryName");
            // Check if the provided data is valid, if not rerender the edit view
            // so the user can correct and resubmit the edit form
            if (ModelState.IsValid)
            {
                // Retrieve the product being edited from the database
                Product product = ProductRepository.GetById(model.ProductId);
                // Update the product object with the data in the model object
                product.Name = model.Name;
                product.Price = model.Price;
                product.QteStock = model.QteStock;
                product.CategoryId = model.CategoryId;
                // If the user wants to change the photo, a new photo will be
                // uploaded and the Photo property on the model object receives
                // the uploaded photo. If the Photo property is null, user did
                // not upload a new photo and keeps his existing photo
                if (model.ImagePath != null)
                {
                    // If a new photo is uploaded, the existing photo must be
                    // deleted. So check if there is an existing photo and delete
                    if (model.ExistingImagePath != null)
                    {
                        string filePath = Path.Combine(hostingEnvironment.WebRootPath, "images", model.ExistingImagePath);
                        System.IO.File.Delete(filePath);
                    }
                    // Save the new photo in wwwroot/images folder and update
                    // PhotoPath property of the product object which will be
                    // eventually saved in the database
                    product.Image = ProcessUploadedFile(model);
                }

                // Call update method on the repository service passing it the
                // product object to update the data in the database table
                Product updatedProduct = ProductRepository.Update(product);
                if (updatedProduct != null)
                    return RedirectToAction("Index");
                else
                    return NotFound();
            }
            return View(model);
        }
        [NonAction]
        private string ProcessUploadedFile(EditViewModel model)
        {
            string uniqueFileName = null;
            if (model.ImagePath != null)
            {
                string uploadsFolder = Path.Combine(hostingEnvironment.WebRootPath, "images");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagePath.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImagePath.CopyTo(fileStream);
                }
            }
            return uniqueFileName;
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            // Charger les catégories
            var categories = CategRepository.GetAll();
            ViewData["Categories"] = categories;

            var product = ProductRepository.GetById(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: ProductController/Delete/5
        // Confirm and delete the product
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ProductRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        // POST: ProductController/Search
        public ActionResult Search(string val)
        {
            // Charger les catégories
            var categories = CategRepository.GetAll();
            ViewData["Categories"] = categories;

            if (string.IsNullOrWhiteSpace(val))
            {
                return View("Index", ProductRepository.GetAll());
            }

            var results = ProductRepository.FindByNameOrCategory(val);
            return View("Index", results);
        }


        // GET: Product/Compare
        public IActionResult Compare()
        {
            // Ici, tu peux récupérer les IDs passés depuis localStorage via query string
            // Exemple : /Product/Compare?ids=1,3,5
            // Si tu veux uniquement afficher une page vide avec JS pour remplir depuis localStorage, tu peux juste renvoyer la vue.

            return View();
        }

      

    }
}
