namespace Tp2.Models.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Review> GetReviewsByProductId(int productId)
        {
            return _context.Reviews
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }

        public void Add(Review review)
        {
            _context.Reviews.Add(review);
            _context.SaveChanges();
        }

        public double GetAverageRating(int productId)
        {
            var reviews = _context.Reviews.Where(r => r.ProductId == productId);
            return reviews.Any() ? reviews.Average(r => r.Rating) : 0;
        }

        public int GetReviewCount(int productId)
        {
            return _context.Reviews.Count(r => r.ProductId == productId);
        }
    }
}
