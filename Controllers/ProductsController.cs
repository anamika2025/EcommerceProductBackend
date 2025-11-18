using EcommerceProductCatalog.Models;
using EcommerceProductCatalog.Services.IRepository;
using EcommerceProductCatalog.Services.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceProductCatalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(
    [FromQuery] string? category,
    [FromQuery] string? search,
    [FromQuery] decimal? minPrice,
    [FromQuery] decimal? maxPrice)
        {
            try
            {
                var products = await _productService.Search(category, search, minPrice, maxPrice);
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while fetching products",
                    details = ex.Message
                });
            }
        }





    }
}
