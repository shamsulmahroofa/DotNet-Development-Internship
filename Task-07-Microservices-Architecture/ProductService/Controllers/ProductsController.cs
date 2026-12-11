
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProductsController : ControllerBase
	{
		private readonly ProductDbContext _context;

		public ProductsController(ProductDbContext context)
		{
			_context = context;
		}

		// GET: api/products
		[HttpGet]
		public async Task<IActionResult> GetProducts()
		{
			var products = await _context.Products.ToListAsync();
			return Ok(products);
		}

		// GET: api/products/5
		[HttpGet("{id}")]
		public async Task<IActionResult> GetProduct(int id)
		{
			var product = await _context.Products.FindAsync(id);

			if (product == null)
			{
				return NotFound(new
				{
					message = "Product not found."
				});
			}

			return Ok(product);
		}

		// POST: api/products
		[HttpPost]
		public async Task<IActionResult> CreateProduct(Product product)
		{
			product.Id = 0;
			product.CreatedAt = DateTime.UtcNow;
			product.UpdatedAt = null;

			_context.Products.Add(product);
			await _context.SaveChangesAsync();

			return CreatedAtAction(
				nameof(GetProduct),
				new { id = product.Id },
				product
			);
		}

		// PUT: api/products/5
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateProduct(
			int id, Product updatedProduct)
		{
			if (id != updatedProduct.Id)
			{
				return BadRequest(new
				{
					message = "Product ID mismatch."
				});
			}

			var product = await _context.Products.FindAsync(id);

			if (product == null)
			{
				return NotFound(new
				{
					message = "Product not found."
				});
			}

			product.Name = updatedProduct.Name;
			product.Description = updatedProduct.Description;
			product.Price = updatedProduct.Price;
			product.StockQuantity = updatedProduct.StockQuantity;
			product.UpdatedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync();

			return Ok(new
			{
				message = "Product updated successfully.",
				product
			});
		}

		// DELETE: api/products/5
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteProduct(int id)
		{
			var product = await _context.Products.FindAsync(id);

			if (product == null)
			{
				return NotFound(new
				{
					message = "Product not found."
				});
			}

			_context.Products.Remove(product);
			await _context.SaveChangesAsync();

			return Ok(new
			{
				message = "Product deleted successfully."
			});
		}
	}
}
