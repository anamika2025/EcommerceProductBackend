using EcommerceProductCatalog.Data;
using EcommerceProductCatalog.Models;
using EcommerceProductCatalog.Services.IRepository;
using Microsoft.EntityFrameworkCore;

namespace EcommerceProductCatalog.Services.Repository
{
    public class ProductService : IProductService
    {
        private readonly ICrudRepository<Product> _repo;
        private readonly ApplicationDbContext _context;

        public ProductService(ICrudRepository<Product> repo, ApplicationDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _repo.GetAllAsync();
        }

        //public async Task<Product?> GetProductByIdAsync(int id)
        //{
        //    if (id <= 0) return null;
        //    return await _repo.GetByIdAsync(id);
        //}

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                    return null;

                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null)
                    return null;

                // convert image path to full URL
                string baseUrl = "https://localhost:7103/";

                if (!string.IsNullOrEmpty(product.ImageUrl) &&
                    !product.ImageUrl.StartsWith("http"))
                {
                    product.ImageUrl = baseUrl + product.ImageUrl;
                }

                return product;
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error fetching product: " + ex.Message);
                throw;   // return 500 to client
            }
        }


        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category)
        {
            return await _repo.FindAsync(p => p.Category == category);
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            return await _repo.FindAsync(p =>
                p.Name.Contains(searchTerm) ||
                p.Description.Contains(searchTerm)
            );
        }

        public async Task<IEnumerable<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _repo.FindAsync(p => p.Price >= minPrice && p.Price <= maxPrice);
        }

        public async Task<IEnumerable<Product>> Search(
     string? category,
     string? search,
     decimal? minPrice,
     decimal? maxPrice)
        {
            try
            {
                IQueryable<Product> query = _context.Products.AsQueryable();

                // Category Filter
                if (!string.IsNullOrWhiteSpace(category))
                    query = query.Where(p => p.Category == category);

                // Search Filter
                if (!string.IsNullOrWhiteSpace(search))
                {
                    string keyword = search.ToLower();
                    query = query.Where(p =>
                        p.Name.ToLower().Contains(keyword) ||
                        p.Description.ToLower().Contains(keyword) ||
                        p.Category.ToLower().Contains(keyword));
                }

                if (minPrice.HasValue)
                    query = query.Where(p => p.Price >= minPrice.Value);

                if (maxPrice.HasValue)
                    query = query.Where(p => p.Price <= maxPrice.Value);

                var products = await query.ToListAsync();

                if (products.Count == 0)
                    return new List<Product>();

                string baseUrl = "https://localhost:7103/";

                foreach (var product in products)
                {
                    if (!string.IsNullOrEmpty(product.ImageUrl))
                    {
                        if (!product.ImageUrl.StartsWith("http"))
                            product.ImageUrl = baseUrl + product.ImageUrl;
                    }
                }

                return products;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Search Error: " + ex.Message);

                throw new Exception("Error while searching products", ex);
            }
        }


    }
}
