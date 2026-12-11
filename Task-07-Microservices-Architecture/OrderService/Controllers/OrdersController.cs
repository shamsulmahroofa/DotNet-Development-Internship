
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Messaging;
using System.Net;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly OrderEventPublisher _eventPublisher;

        public OrdersController(
            OrderDbContext context,
            IHttpClientFactory httpClientFactory,
            OrderEventPublisher eventPublisher)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _eventPublisher = eventPublisher;
        }

        // GET: api/orders
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _context.Orders.ToListAsync();

            return Ok(orders);
        }

        // GET: api/orders/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return NotFound(new
                {
                    message = "Order not found."
                });

            return Ok(order);
        }

        // POST: api/orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder(
            CreateOrderDto model)
        {
            // Communicate with ProductService
            var client = _httpClientFactory
                .CreateClient("ProductService");

            HttpResponseMessage response;

            try
            {
                response = await client.GetAsync(
                    $"api/products/{model.ProductId}");
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message = "ProductService is unavailable."
                });
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                return BadRequest(new
                {
                    message = "The requested product does not exist."
                });

            if (!response.IsSuccessStatusCode)
                return StatusCode(502, new
                {
                    message = "Could not validate the product."
                });

            var product = await response.Content
                .ReadFromJsonAsync<ProductResponse>();

            if (product == null)
                return StatusCode(502, new
                {
                    message = "Invalid response from ProductService."
                });

            if (product.StockQuantity < model.Quantity)
                return BadRequest(new
                {
                    message = "Insufficient product stock."
                });

            // Create order
            var order = new Order
            {
                CustomerName = model.CustomerName,
                CustomerEmail = model.CustomerEmail,
                ProductId = model.ProductId,
                Quantity = model.Quantity,
                UnitPrice = product.Price,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            // Publish OrderCreated event to RabbitMQ
            await _eventPublisher.PublishOrderCreatedAsync(
                new OrderCreatedEvent
                {
                    OrderId = order.Id,
                    CustomerName = order.CustomerName,
                    CustomerEmail = order.CustomerEmail,
                    ProductId = order.ProductId,
                    Quantity = order.Quantity,
                    UnitPrice = order.UnitPrice,
                    TotalAmount = order.UnitPrice * order.Quantity,
                    CreatedAt = order.CreatedAt
                });

            return CreatedAtAction(
                nameof(GetOrder),
                new { id = order.Id },
                order
            );
        }

        // PUT: api/orders/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(
            int id, Order updatedOrder)
        {
            if (id != updatedOrder.Id)
                return BadRequest(new
                {
                    message = "Order ID mismatch."
                });

            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return NotFound(new
                {
                    message = "Order not found."
                });

            order.CustomerName = updatedOrder.CustomerName;
            order.CustomerEmail = updatedOrder.CustomerEmail;
            order.Status = updatedOrder.Status;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(order);
        }

        // DELETE: api/orders/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return NotFound(new
                {
                    message = "Order not found."
                });

            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Order deleted successfully."
            });
        }
    }

    // Response model for ProductService
    public class ProductResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
    }
}
