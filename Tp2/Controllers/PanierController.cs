using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Tp2.Models;
using Tp2.Models.Help;
using Tp2.Models.Repositories;
using Tp2.ViewModels;
using Stripe.Checkout;

namespace Tp2.Controllers
{
    public class PanierController : Controller
    {
        readonly IProductRepository productRepository;
        readonly IOrderRepository orderRepository;
        private readonly UserManager<IdentityUser> userManager;

        public PanierController(IProductRepository productRepository,
                                IOrderRepository orderRepository,
                                UserManager<IdentityUser> userManager)
        {
            this.productRepository = productRepository;
            this.orderRepository = orderRepository;
            this.userManager = userManager;
        }

        public ActionResult Index()
        {
            ViewBag.Liste = ListeCart.Instance.Items;
            ViewBag.total = ListeCart.Instance.GetSubTotal();
            return View();
        }

        public ActionResult AddProduct(int id)
        {
            Product pp = productRepository.GetById(id);
            ListeCart.Instance.AddItem(pp);
            ViewBag.Liste = ListeCart.Instance.Items;
            ViewBag.total = ListeCart.Instance.GetSubTotal();
            return View();
        }

        [HttpPost]
        public ActionResult PlusProduct(int id)
        {
            Product pp = productRepository.GetById(id);
            ListeCart.Instance.AddItem(pp);
            Item trouve = ListeCart.Instance.Items.FirstOrDefault(a => a.Prod.ProductId == pp.ProductId);

            var results = new
            {
                ct = 1,
                Total = ListeCart.Instance.GetSubTotal(),
                Quatite = trouve.quantite,
                TotalRow = trouve.TotalPrice
            };
            return Json(results);
        }

        [HttpPost]
        public ActionResult MinusProduct(int id)
        {
            Product pp = productRepository.GetById(id);
            ListeCart.Instance.SetLessOneItem(pp);
            Item trouve = ListeCart.Instance.Items.FirstOrDefault(a => a.Prod.ProductId == pp.ProductId);

            if (trouve != null)
            {
                var results = new
                {
                    Total = ListeCart.Instance.GetSubTotal(),
                    Quatite = trouve.quantite,
                    TotalRow = trouve.TotalPrice,
                    ct = 1
                };
                return Json(results);
            }
            else
            {
                return Json(new { ct = 0 });
            }
        }

        [HttpPost]
        public ActionResult RemoveProduct(int id)
        {
            Product pp = productRepository.GetById(id);
            ListeCart.Instance.RemoveItem(pp);
            return Json(new { Total = ListeCart.Instance.GetSubTotal() });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { returnUrl = Request.Path });

            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account", new { returnUrl = Request.Path });

            var cartItems = ListeCart.Instance.Items.ToList();
            var totalAmount = ListeCart.Instance.GetSubTotal();
            var viewModel = new OrderViewModel
            {
                CartItems = cartItems.Select(item => new CartItemViewModel
                {
                    ProductName = item.Prod.Name,
                    Quantity = item.quantite,
                    Price = item.Prod.Price
                }).ToList(),
                TotalAmount = totalAmount
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(OrderViewModel model)
        {
            var cartItems = ListeCart.Instance.Items.ToList();
            model.CartItems = cartItems.Select(item => new CartItemViewModel
            {
                ProductName = item.Prod.Name,
                Quantity = item.quantite,
                Price = item.Prod.Price
            }).ToList();
            model.TotalAmount = ListeCart.Instance.GetSubTotal();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Une erreur est survenue. Veuillez vérifier les informations.";
                return View(model);
            }

            var user = userManager.GetUserAsync(User).Result;
            if (user == null)
            {
                TempData["ErrorMessage"] = "Utilisateur non authentifié.";
                return RedirectToAction("Login", "Account", new { returnUrl = Request.Path });
            }

            var order = new Order
            {
                CustomerName = user.UserName,
                Email = user.Email,
                Address = model.Address,
                TotalAmount = model.TotalAmount,
                OrderDate = DateTime.Now,
                UserId = user.Id,
                PaymentMethod = model.PaymentMethod, // ici le mode choisi (Stripe ou cash)
                Items = model.CartItems.Select(item => new OrderItem
                {
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    Price = item.Price
                }).ToList()
            };

            // Sauvegarde de la commande
            orderRepository.Add(order);

            // 🔥 D'abord décrémenter le stock
            foreach (var item in ListeCart.Instance.Items)
            {
                productRepository.DecreaseStock(item.Prod.ProductId, item.quantite);
            }

            // ✔️ Ensuite vider le panier 
            ListeCart.Instance.Items.Clear();


            TempData["SuccessMessage"] = "Votre commande a été passée avec succès.";
            return RedirectToAction("Confirmation", new { orderId = order.Id });
        }

        public async Task<IActionResult> Confirmation(int orderId)
        {
            var order = orderRepository.GetById(orderId);

            if (order == null)
                return NotFound("Commande introuvable.");

            if (order.UserId != null)
                order.User = await userManager.FindByIdAsync(order.UserId);

            return View(order);
        }


        [HttpPost]
        public IActionResult CreateCheckoutSession(decimal totalAmount)
        {
            var domain = $"{Request.Scheme}://{Request.Host}";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = ListeCart.Instance.Items.Select(item => new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmountDecimal = item.Prod.Price * 100,
                        Currency = "eur",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Prod.Name
                        }
                    },
                    Quantity = item.quantite
                }).ToList(),
                Mode = "payment",
                SuccessUrl = domain + "/Panier/PaymentSuccess?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = domain + "/Panier/PaymentCancel"
            };

            var service = new SessionService();
            Session session = service.Create(options);

            return Redirect(session.Url);
        }

        public IActionResult PaymentSuccess(string session_id)
        {
            var service = new SessionService();
            var session = service.Get(session_id);

            if (session.PaymentStatus == "paid")
            {
                var user = userManager.GetUserAsync(User).Result;

                // Création de commande Stripe
                var order = new Order
                {
                    CustomerName = user.UserName,
                    Email = user.Email,
                    Address = "Adresse fournie", // TODO : récupérer l’adresse réelle !
                    TotalAmount = (decimal)(session.AmountTotal / 100.0m),
                    OrderDate = DateTime.Now,
                    UserId = user.Id,
                    PaymentMethod = "Stripe",
                    Items = ListeCart.Instance.Items.Select(item => new OrderItem
                    {
                        ProductName = item.Prod.Name,
                        Quantity = item.quantite,
                        Price = item.Prod.Price
                    }).ToList()
                };

                orderRepository.Add(order);

                // 🟢 Stock seulement ici !!
                foreach (var item in ListeCart.Instance.Items)
                {
                    productRepository.DecreaseStock(item.Prod.ProductId, item.quantite);
                }

                // Vider panier
                ListeCart.Instance.Items.Clear();

                return RedirectToAction("Confirmation", new { orderId = order.Id });
            }

            return RedirectToAction("PaymentCancel");
        }

        public IActionResult PaymentCancel()
        {
            TempData["ErrorMessage"] = "Le paiement a été annulé ou échoué.";
            return RedirectToAction("Index");
        }
    }
}
