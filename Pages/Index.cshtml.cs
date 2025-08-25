using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace ProductCatalog.Pages
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

    public class IndexModel : PageModel
    {
        public List<ProductModel> Products { get; set; }

        public void OnGet()
        {
            Products = new List<ProductModel>
            {
                new ProductModel { Id = 1, Name = "Produto 1", Price = 999.99m },
                new ProductModel { Id = 2, Name = "Produto 2", Price = 199.90m },
                new ProductModel { Id = 3, Name = "Produto 3", Price = 459.99m }
            };
        }
    }
}