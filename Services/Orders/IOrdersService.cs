using AuraPerfume.Models;

namespace AuraPerfume.Services.Orders
{
    public interface IOrdersService
    {

        public Task<bool> CreateNewOrder(Product product);
        public Task<List<Order>> GetOrdersAsyncForVendor();
        public Task<List<Order>> GetOrdersAsyncForCustomer();
        public Task<List<Order>> GetOrdersAsyncForDriver();





    }
}
