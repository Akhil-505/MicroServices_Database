using Microsoft.AspNetCore.Mvc;
using Orders_Ms.Controllers.Models;
using System.Net;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Orders_Ms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        public readonly AppDbContext _context;
        HttpClient client;
        public OrderController(AppDbContext appDbContext) { 
            _context = appDbContext;
            client = new HttpClient();

        }
        // GET: api/<OrderController>
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Orders.ToList());
        }

        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            return Ok(await _context.Orders.FindAsync(id));
        }

        // POST api/<OrderController>
        [HttpPost]
        public async Task<IActionResult> Post(int productId,int Quantity)
        {
            var response = await client.GetAsync($"http://localhost:5263/products/{productId}");
            if (response.StatusCode==HttpStatusCode.NotFound)
            {
                return NotFound("Product With Given Product Id Not there");
            }
            Product product=await response.Content.ReadFromJsonAsync<Product>();
            if (product.Stock == 0)
            {
                return Ok($"{product.Name} is Out Of Stock.Please Try Again");
            }
            if (product.Stock >= Quantity)
            {
                Order order = new Order { ProductId = productId,Quantity=Quantity };
                order.Amount = order.Quantity * product.Price;
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                product.Stock -= order.Quantity;
                await client.PutAsJsonAsync<Product>($"http://localhost:5263/products/{product.ProductId}", product);
                return Ok($"Order Placed Successfully With Id :{order.OrderId}");
            }
            else
            {
                return Ok($"please choose from Available Quantity: {product.Stock}");
            }
        }
    }
}
