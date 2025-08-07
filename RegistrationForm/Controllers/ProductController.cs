using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Services;

namespace ProductManagement.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index()
        {
            var Products=_productService.GetAllProducts();
            return View(Products);
        }
        public IActionResult Details(int id)
        {
            var Products= _productService.GetProductById(id);
            if (Products == null) 
               return NotFound();
            return View(Products);
            
        }
    }
}
