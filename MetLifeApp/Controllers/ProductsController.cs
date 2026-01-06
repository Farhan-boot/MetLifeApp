using MetLifeApp.Concurrent;
using MetLifeApp.Entities;
using MetLifeApp.Repository;
using Microsoft.AspNetCore.Mvc;

namespace MetLifeApp.Controllers
{
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductRepository _repo;

        public ProductsController(ProductRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create(Product product)
        {
            try
            {
                product.Id = Guid.NewGuid().ToString();
                await _repo.InsertAsync(product);
                return Ok("Saved to MongoDB");
            }
            catch
            {
                ProductQueue.Queue.Enqueue(product);
                return Accepted("MongoDB down. Saved in queue.");
            }
        }
    }
}
