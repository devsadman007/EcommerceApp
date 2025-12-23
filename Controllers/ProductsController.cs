using EcommerceApp.Data;
using EcommerceApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers
{
    public class ProductsController : Controller
    {
        [HttpGet]
        public IActionResult Manage()
        {
            return View(ProductStore.Products);
        }

        [HttpPost]
        public IActionResult Manage(Product product)
        {
            if (ModelState.IsValid)
            {
                product.Id = ProductStore.Products.Any()
                    ? ProductStore.Products.Max(p => p.Id) + 1
                    : 1;

                ProductStore.Products.Add(product);
                ViewBag.Message = "Product added successfully!";
            }

            return View(ProductStore.Products);
        }
    }
}
