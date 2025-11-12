using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task1Api.Data;
using Task1Api.DTOS;
using Task1Api.Models;

namespace Task1Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {

        ApplicationDbContext _context = new ApplicationDbContext();

        [HttpPost("")]
        public IActionResult Create(CreateCategory request)
        {
            var category = new Category()
            {
                Name = request.Name,
            };
            _context.Categories.Add(category);
            _context.SaveChanges();
            return Ok(new { message = "Category created successfully", category.Id });
        }

        [HttpGet("")]
        public IActionResult GetAll()
        {
            //var categories = _context.Categories.ToList();
            //var categoryDto = new List<CreateCategory>();
            //foreach (var category in categories)
            //{
            //    categoryDto.Add(new CreateCategory()
            //    {
            //        Name=category.Name,
            //    });
            //}
            var categoryDto = _context.Categories.Select(category => new CategoriesDto()
            {
                Name=category.Name,
                Id=category.Id
            }).ToList();
            return Ok(new { categories=categoryDto });
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();

            var categoryDto = new CategoriesDto
            {
                Id = category.Id,
                Name = category.Name
            };

            return Ok(categoryDto);
        }

        [HttpPatch("{id}")]
        public IActionResult Update(int id, CreateCategory request)
        {
            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();

            category.Name = request.Name;
            _context.SaveChanges();

            return Ok(new { message = "Category updated successfully" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();

            _context.Categories.Remove(category);
            _context.SaveChanges();

            return Ok(new { message = "Category deleted successfully" });
        }
    }
}
