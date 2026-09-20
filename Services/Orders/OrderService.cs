using AuraPerfume.Database;
using AuraPerfume.Models;

namespace AuraPerfume.Services.Orders
{
    public class OrderService : IOrdersService
    {

        AppDbContext _context;

        public OrderService(AppDbContext context ){
            _context = context;
        }



        public async Task<bool> CreateNewOrder(Product product)
        {

            if (product is not null)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return true;
            }

                return false;
 
}

        public async Task<List<Order>> GetOrdersAsyncForCustomer()
        {

        





        }

        public Task<List<Order>> GetOrdersAsyncForDriver()
        {
            throw new NotImplementedException();
        }

        public Task<List<Order>> GetOrdersAsyncForVendor()
        {
            throw new NotImplementedException();
        }
    }
}
