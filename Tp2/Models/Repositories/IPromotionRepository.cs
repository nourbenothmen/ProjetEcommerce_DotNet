namespace Tp2.Models.Repositories
{
    public interface IPromotionRepository
    {
        IEnumerable<Promotion> GetAll();
        Promotion GetById(int id);
        void Add(Promotion promotion);
        void Update(Promotion promotion);
        void Delete(int id);
        IEnumerable<Product> GetProductsInPromotion(int promotionId);
        IEnumerable<Promotion> GetActivePromotions();
        void AddProductToPromotion(int productId, int promotionId);
        void RemoveProductFromPromotion(int productId, int promotionId);
    }
}