using Mapster;
using Microsoft.AspNetCore.Mvc;
using Task1Api.Data;
using Task1Api.DTOS;
using Task1Api.Models;

namespace Task1Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        ApplicationDbContext _context= new ApplicationDbContext();

        [HttpGet("")]
        public IActionResult GetAll()
        {
            var products = _context.Products
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : null
                })
                .ToList();

            return Ok(new { products });
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name
            };

            return Ok(productDto);
        }

        [HttpPost("")]
        public IActionResult Create(CreateProduct request)
        {
            var category = _context.Categories.Find(request.CategoryId);
            if (category == null) return BadRequest("Category not found");

            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                CategoryId = request.CategoryId
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            return Ok(new { message = "Product created successfully", product.Id });
        }




        [HttpPatch("{id}")]
        public IActionResult Update(int id, CreateProduct request)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            var category = _context.Categories.Find(request.CategoryId);
            if (category == null) return BadRequest("Category not found");

            product.Name = request.Name;
            product.Description = request.Description;
            product.CategoryId = request.CategoryId;

            _context.SaveChanges();
            return Ok(new { message = "Product updated successfully" });
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();
            return Ok(new { message = "Product deleted successfully" });
        }
    }
}
