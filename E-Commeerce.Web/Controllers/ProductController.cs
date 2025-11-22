using E_Commeerce.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commeerce.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        //Get : BaseUrl/api/product/{id}
        [HttpGet("{id}")]
        public ActionResult<Product> Get(int id)
        {

            return new Product { Id = id, Name = "Sample Product" };
        }

        //Get : BaseUrl/api/product
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1" },
                new Product { Id = 2, Name = "Product 2" },
                new Product { Id = 3, Name = "Product 3" }
            };
            return products;
        }
    }
}
