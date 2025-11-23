using Microsoft.EntityFrameworkCore;

namespace Tp2.Models.Repositories
{
    public class PromotionRepository : IPromotionRepository
    {
        private readonly AppDbContext _context;

        public PromotionRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Promotion> GetAll()
        {
            return _context.Promotions
                .Include(p => p.ProductPromotions)
                    .ThenInclude(pp => pp.Product)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
        }

        public Promotion GetById(int id)
        {
            return _context.Promotions
                .Include(p => p.ProductPromotions)
                    .ThenInclude(pp => pp.Product)
                .FirstOrDefault(p => p.PromotionId == id);
        }

        public void Add(Promotion promotion)
        {
            _context.Promotions.Add(promotion);
            _context.SaveChanges();
        }

        public void Update(Promotion promotion)
        {
            _context.Promotions.Update(promotion);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var promotion = _context.Promotions.Find(id);
            if (promotion != null)
            {
                _context.Promotions.Remove(promotion);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Product> GetProductsInPromotion(int promotionId)
        {
            return _context.ProductPromotions
                .Where(pp => pp.PromotionId == promotionId)
                .Include(pp => pp.Product)
                    .ThenInclude(p => p.Category)
                .Select(pp => pp.Product)
                .ToList();
        }

        public IEnumerable<Promotion> GetActivePromotions()
        {
            var now = DateTime.Now.Date;
            return _context.Promotions
                .Where(p => p.IsActive && p.StartDate <= now && p.EndDate >= now)
                .Include(p => p.ProductPromotions)
                .ToList();
        }

        public void AddProductToPromotion(int productId, int promotionId)
        {
            var exists = _context.ProductPromotions
                .Any(pp => pp.ProductId == productId && pp.PromotionId == promotionId);

            if (!exists)
            {
                _context.ProductPromotions.Add(new ProductPromotion
                {
                    ProductId = productId,
                    PromotionId = promotionId
                });
                _context.SaveChanges();
            }
        }

        public void RemoveProductFromPromotion(int productId, int promotionId)
        {
            var productPromotion = _context.ProductPromotions
                .FirstOrDefault(pp => pp.ProductId == productId && pp.PromotionId == promotionId);

            if (productPromotion != null)
            {
                _context.ProductPromotions.Remove(productPromotion);
                _context.SaveChanges();
            }
        }
    }
}