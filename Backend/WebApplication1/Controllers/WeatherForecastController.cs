using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Entities;
using WebApplication1.ViewModel;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet]
        [Route("GetProducts")]
        public async Task<IActionResult> GetProducts()
        {
            //var result = new List<ProductViewModel>()
            //{
            //    new ProductViewModel()
            //    {
            //        Id = 1,
            //        Name = "TV"
            //    },
            //    new ProductViewModel()
            //    {
            //        Id = 1,
            //        Name = "Washing Machine"
            //    },
            //    new ProductViewModel()
            //    {
            //        Id = 1,
            //        Name = "Fridge"
            //    }
            //};
                using var context = new MyDbContext();

            var products = await context.Product.ToListAsync();
            return Ok(products);
        }
    }
}
