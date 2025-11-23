namespace Tp2.Models.Repositories
{
    public interface IReviewRepository
    {
        IEnumerable<Review> GetReviewsByProductId(int productId);
        void Add(Review review);
        double GetAverageRating(int productId);
        int GetReviewCount(int productId);
    }
}
