using Microsoft.AspNetCore.Mvc;
using MVC_Intro.Data;
using MVC_Intro.Models;

namespace SweetShop.Controllers
{
    public class ProductsController : Controller
    {

        private readonly ShopDbContext _context;

  

        public ProductsController(ShopDbContext context)
        {
            _context = context;
        }


        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            _context.Add(product);

            _context.SaveChanges();
            return View("Index");
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Index()
        {

            return View();
        }

        [HttpGet]
        public IActionResult Products()
        {


            return View(_context.Products.ToList());
        }

        [HttpGet]
        public IActionResult ProductDetails(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
