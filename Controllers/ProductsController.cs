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
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid product ID.");

                var product = await _productService.GetProductByIdAsync(id);

                if (product == null)
                    return NotFound($"Product with ID {id} not found.");

                return Ok(product);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching product {id}: {ex.Message}");

                return StatusCode(500, "An error occurred while fetching the product.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts( [FromQuery] string? category, [FromQuery] string? search,  [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice)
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
