using Microsoft.EntityFrameworkCore;

namespace Tp2.Models.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        readonly AppDbContext context;
        public OrderRepository(AppDbContext context)
        {
            this.context = context;
        }
        public void Add(Order o)
        {
            context.Orders.Add(o);
            context.SaveChanges();
        }
        public Order GetById(int id)
        {
            return context.Orders
            .Include(o => o.Items)
            .Include(o => o.User)
            .FirstOrDefault(o => o.Id == id);
        }
    }

}
