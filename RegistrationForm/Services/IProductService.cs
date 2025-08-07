using ProductManagement.Models;

namespace ProductManagement.Services
{
    public interface IProductService
    {
        void AddProduct(string name);
        IEnumerable<Product>GetAllProducts();
        Product GetProductById(int  id);
    }
}
