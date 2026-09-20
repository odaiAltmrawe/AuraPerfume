using AuraPerfume.Models;
namespace AuraPerfume.Services.Products
{
    public interface IProductService
    {
        public Task<List<Product>> GetProductsforCustomer();
        public Task<List<Product>> GetProductsforVendor();
        public Task<List<Product>> GetProductsforDriver();
        public Task<Product> GetProductById(int Id);
        public Task<Product> AddNewProduct(Product product);
    }
}
