using Microsoft.AspNetCore.Mvc;
using ProductAPI.Data;
using ProductAPI.Models;

namespace ProductAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController: ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductsController(AppDbContext context)
        {
            _context = context;
        }
        
        [HttpGet] 
        public IActionResult GetProducts() => Ok(_context.Products.ToList()); 
        [HttpGet("{id}")] 
        public IActionResult GetProduct(int id) { 
            var product = _context.Products.Find(id); 
            return product == null ? NotFound() : Ok(product); 
        }
        [HttpPost] 
        public IActionResult CreateProduct(Product product) { 
            _context.Products.Add(product); 
            _context.SaveChanges(); 
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product); 
        }
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product product) { 
            var existing = _context.Products.Find(id); 
            if (existing == null) 
                return NotFound(); 
            existing.Name = product.Name; 
            existing.Price = product.Price; 
            _context.SaveChanges(); 
            return NoContent(); 
        }
        [HttpDelete("{id}")] 
        public IActionResult DeleteProduct(int id) { 
            var product = _context.Products.Find(id); 
            if (product == null) 
                return NotFound(); 
            _context.Products.Remove(product); 
            _context.SaveChanges(); 
            return NoContent(); }
    }
}
